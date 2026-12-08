using System.Globalization;

namespace maui_met_graph_test;

/// <summary>Long-term monthly summary of a daily weather record. Arrays are Jan..Dec.</summary>
/// <param name="RainMm">Mean monthly rainfall total, mm.</param>
/// <param name="MaxTempC">Mean daily maximum temperature, °C.</param>
/// <param name="MinTempC">Mean daily minimum temperature, °C.</param>
public sealed record MonthlyClimatology(
	int FirstYear,
	int LastYear,
	double[] RainMm,
	double[] MaxTempC,
	double[] MinTempC);

public sealed class MetParseException(string message) : Exception(message);

/// <summary>
/// Parses a .met weather file and reduces its daily rows to long-term monthly averages.
/// Plain C# with no MAUI dependencies.
/// </summary>
public static class MetParser
{
	// Only these columns are needed. Everything else (site, dates, radn, evap, vp, code...) varies
	// between files and is ignored.
	static readonly string[] Required = ["year", "day", "maxt", "mint", "rain"];

	public static MonthlyClimatology Parse(string text)
	{
		var lines = text.TrimStart('\uFEFF').Split('\n');

		var headerIndex = Array.FindIndex(lines, IsHeader);
		if (headerIndex == -1)
			throw new MetParseException("No data table found. Is this a .met weather file?");

		var columns = Fields(lines[headerIndex]).Select(c => c.ToLowerInvariant()).ToArray();
		var missing = Required.Where(name => !columns.Contains(name)).ToArray();
		if (missing.Length > 0)
			throw new MetParseException($"Missing expected column(s): {string.Join(", ", missing)}");

		int iYear = Array.IndexOf(columns, "year"), iDay = Array.IndexOf(columns, "day");
		int iMax = Array.IndexOf(columns, "maxt"), iMin = Array.IndexOf(columns, "mint");
		int iRain = Array.IndexOf(columns, "rain");

		var rainSum = new double[12];
		var maxSum = new double[12];
		var minSum = new double[12];
		var dayCount = new int[12];
		var years = new SortedSet<int>();

		// Rows that aren't numeric data (the units line, blanks, stray comments) fail the checks
		// below and are skipped, so it doesn't matter how many lines sit between header and data.
		foreach (var line in lines.Skip(headerIndex + 1))
		{
			var f = Fields(line);
			if (f.Length < columns.Length) continue;

			if (!Num(f[iYear], out var year) || !Num(f[iDay], out var day) ||
				!Num(f[iRain], out var rain) || !Num(f[iMax], out var maxT) ||
				!Num(f[iMin], out var minT)) continue;
			if (day < 1 || day > 366 || year < 1 || year > 9999) continue;

			var month = new DateTime((int)year, 1, 1).AddDays(day - 1).Month - 1; // 0-11
			years.Add((int)year);
			rainSum[month] += rain;
			maxSum[month] += maxT;
			minSum[month] += minT;
			dayCount[month]++;
		}

		if (years.Count == 0 || dayCount.Contains(0))
			throw new MetParseException("The file does not contain a full year of daily data.");

		return new MonthlyClimatology(
			years.Min,
			years.Max,
			rainSum.Select(total => total / years.Count).ToArray(),
			maxSum.Select((sum, m) => sum / dayCount[m]).ToArray(),
			minSum.Select((sum, m) => sum / dayCount[m]).ToArray());
	}

	/// <summary>
	/// The header is the first non-comment line naming both a "year" and a "day" column. The first
	/// column can be anything (site, xDate, #Date, or nothing special), so we don't anchor on it.
	/// Comment lines start with "!"; a leading "#" is NOT a comment because some files use #Date
	/// as a column name.
	/// </summary>
	static bool IsHeader(string line)
	{
		var trimmed = line.Trim();
		if (trimmed.Length == 0 || trimmed[0] == '!') return false;
		var names = Fields(trimmed).Select(n => n.ToLowerInvariant()).ToHashSet();
		return names.Contains("year") && names.Contains("day");
	}

	static string[] Fields(string line) =>
		line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

	static bool Num(string s, out double value) =>
		double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
		double.IsFinite(value);
}
