using System.Globalization;
using MauiMetGraphTest.Core.Models;

namespace MauiMetGraphTest.Core.Parsing;

/// <summary>
/// Converts daily .met weather rows into a 12-month climatology summary.
/// This class has no MAUI dependencies and can be used by the app or tests independently.
/// </summary>
public static class MetParser
{
	// APSIM-style .met files can contain many optional columns. Only these five affect the chart.
	static readonly string[] RequiredColumnNames = ["year", "day", "maxt", "mint", "rain"];

	/// <summary>
	/// Parses a complete .met file. Rows that are non-numeric or outside valid year/day ranges are ignored.
	/// </summary>
	/// <exception cref="MetParseException">
	/// Thrown when the table header is missing, required columns are absent, or no complete year is available.
	/// </exception>
	public static MonthlyClimatology Parse(string text)
	{
		var lines = text.TrimStart('\uFEFF').Split('\n');

		var headerIndex = Array.FindIndex(lines, IsHeaderLine);
		if (headerIndex == -1)
			throw new MetParseException("No data table found. Is this a .met weather file?");

		var columnNames = SplitFields(lines[headerIndex]).Select(name => name.ToLowerInvariant()).ToArray();
		var missingColumns = RequiredColumnNames.Where(name => !columnNames.Contains(name)).ToArray();
		if (missingColumns.Length > 0)
			throw new MetParseException($"Missing expected column(s): {string.Join(", ", missingColumns)}");

		var columnIndexes = new ColumnIndexes(columnNames);
		var rainTotals = new double[12];
		var maxTemperatureTotals = new double[12];
		var minTemperatureTotals = new double[12];
		var temperatureObservationCounts = new int[12];
		var years = new SortedSet<int>();

		// Units lines, comments, blank lines, and malformed data may appear after the header.
		// Ignore those rows instead of allowing one bad row to invalidate the whole file.
		foreach (var line in lines.Skip(headerIndex + 1))
		{
			var fields = SplitFields(line);
			if (fields.Length < columnNames.Length)
				continue;

			if (!TryParseNumber(fields[columnIndexes.Year], out var year)
				|| !TryParseNumber(fields[columnIndexes.Day], out var day)
				|| !TryParseNumber(fields[columnIndexes.Rain], out var rain)
				|| !TryParseNumber(fields[columnIndexes.MaxTemperature], out var maxTemperature)
				|| !TryParseNumber(fields[columnIndexes.MinTemperature], out var minTemperature))
				continue;

			if (day < 1 || day > 366 || year < 1 || year > 9999)
				continue;

			var monthIndex = new DateTime((int)year, 1, 1).AddDays(day - 1).Month - 1;
			years.Add((int)year);
			rainTotals[monthIndex] += rain;
			maxTemperatureTotals[monthIndex] += maxTemperature;
			minTemperatureTotals[monthIndex] += minTemperature;
			temperatureObservationCounts[monthIndex]++;
		}

		if (years.Count == 0 || temperatureObservationCounts.Contains(0))
			throw new MetParseException("The file does not contain a full year of daily data.");

		// Rainfall is averaged across years; temperatures are averaged across daily observations.
		return new MonthlyClimatology(
			years.Min,
			years.Max,
			rainTotals.Select(total => total / years.Count).ToArray(),
			maxTemperatureTotals.Select((total, monthIndex) => total / temperatureObservationCounts[monthIndex]).ToArray(),
			minTemperatureTotals.Select((total, monthIndex) => total / temperatureObservationCounts[monthIndex]).ToArray());
	}

	/// <summary>
	/// Finds the first non-comment line that declares both the year and day columns.
	/// A leading "#" is kept as data because files may use "#Date" as a column name.
	/// </summary>
	static bool IsHeaderLine(string line)
	{
		var trimmed = line.Trim();
		if (trimmed.Length == 0 || trimmed[0] == '!')
			return false;

		var names = SplitFields(trimmed).Select(name => name.ToLowerInvariant()).ToHashSet();
		return names.Contains("year") && names.Contains("day");
	}

	static string[] SplitFields(string line) =>
		line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

	static bool TryParseNumber(string value, out double number) =>
		double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
		&& double.IsFinite(number);

	sealed class ColumnIndexes
	{
		public ColumnIndexes(string[] columnNames)
		{
			Year = Array.IndexOf(columnNames, "year");
			Day = Array.IndexOf(columnNames, "day");
			Rain = Array.IndexOf(columnNames, "rain");
			MaxTemperature = Array.IndexOf(columnNames, "maxt");
			MinTemperature = Array.IndexOf(columnNames, "mint");
		}

		public int Year { get; }
		public int Day { get; }
		public int Rain { get; }
		public int MaxTemperature { get; }
		public int MinTemperature { get; }
	}
}
