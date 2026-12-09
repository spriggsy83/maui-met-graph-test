using MauiMetGraphTest.Core.Parsing;
using Xunit;

namespace MauiMetGraphTest.Tests;

/// <summary>
/// Real-world .met column layouts and file quirks. Each synthetic file gives maxt, mint and rain
/// known values and fills every other column with junk (7.7), so reading the wrong column fails.
/// </summary>
public class MetParserLayoutTests
{
	// Header and units lines copied from real files that differ in their extra columns.
	public static IEnumerable<object[]> ColumnLayouts()
	{
		yield return Layout("no site column, with vp and code", "  ",
			"year  day radn  maxt   mint  rain  evap    vp   code",
			"()   () (MJ/m^2) (oC)  (oC)  (mm)  (mm) (hPa)     ()");
		yield return Layout("tab separated, xDate first", "\t",
			"xDate\tyear\tday\train\tmaxt\tmint\tmean\tradn\twind\tvp",
			"()\t()\t()\t(mm)\t(oC)\t(oC)\t(oC)\t(MJ/m2)\t(m/s)\t(mbar)");
		yield return Layout("two radn columns and diffuse fraction", "   ",
			"year   day   radnSILO   radn   DiffuseFraction   maxt   mint   rain   evap   vp   code",
			"()   ()   (MJ/m^2)   (MJ/m^2)   ()   (oC)   (oC)   (mm)   (mm)   (hPa)   ()");
		yield return Layout("minimal, site first, mislabelled units", "    ",
			"site        year    day     radn    maxt    mint    rain",
			"()           ()      ()      ()     (MJ)    (oC)    (oC)");
		yield return Layout("tab separated, #Date first", "\t",
			"#Date\tyear\tday\train\tmaxt\tmint\tmean\tradn\twind\tvp",
			"()\t()\t()\t(mm)\t(oC)\t(oC)\t(oC)\t(MJ/m2/d)\t(m/s)\t(mbar)");
	}

	[Theory]
	[MemberData(nameof(ColumnLayouts))]
	public void Parse_readsTheRightColumnsForEveryLayout(string name, string separator, string header, string units)
	{
		var result = MetParser.Parse(BuildFile(header, units, separator));

		Assert.Equal(2001, result.FirstYear);
		Assert.Equal(2001, result.LastYear);
		AssertNear(31, result.RainMm[0], name); // 31 January days x 1 mm
		foreach (var maxTemp in result.MaxTempC)
			AssertNear(30, maxTemp, name);
		foreach (var minTemp in result.MinTempC)
			AssertNear(10, minTemp, name);
	}

	[Fact]
	public void Parse_toleratesMissingUnitsLineAndExtraLinesBeforeTheData()
	{
		var (_, separator, header, units) = Unpack(FirstLayout());

		var withoutUnits = MetParser.Parse(BuildFile(header, units, separator, includeUnits: false));
		var withExtraLines = MetParser.Parse(header + "\n" + units + "\n\n! note\n" + Rows(header, separator));

		AssertNear(31, withoutUnits.RainMm[0], "no units line");
		AssertNear(31, withExtraLines.RainMm[0], "extra lines");
	}

	[Fact]
	public void Parse_ignoresCommentLinesThatMentionColumnNames()
	{
		var (_, separator, header, units) = Unpack(FirstLayout());
		var comment = "! the year and day columns are followed by maxt mint rain\n";

		var result = MetParser.Parse(comment + BuildFile(header, units, separator));

		AssertNear(31, result.RainMm[0], "comment line");
	}

	[Fact]
	public void Parse_handlesByteOrderMarkAndWindowsLineEndings()
	{
		var (_, separator, header, units) = Unpack(FirstLayout());
		var text = "\uFEFF" + BuildFile(header, units, separator).Replace("\n", "\r\n");

		var result = MetParser.Parse(text);

		AssertNear(31, result.RainMm[0], "BOM and CRLF");
	}

	[Fact]
	public void Parse_matchesLongTermAveragesOfTheGoondiwindiSampleFile()
	{
		// Copied next to the test assembly by the test project (see its .csproj).
		var path = Path.Combine(AppContext.BaseDirectory, "sample-data", "AU_Goondiwindi.met");

		var result = MetParser.Parse(File.ReadAllText(path));

		Assert.Equal(1940, result.FirstYear);
		Assert.Equal(1989, result.LastYear);
		AssertNear(79.7, result.RainMm[0], "January rain");
		AssertNear(33.6, result.MaxTempC[0], "January max");
		AssertNear(5.0, result.MinTempC[6], "July min");
	}

	static readonly Dictionary<string, string> KnownValues = new()
	{
		["maxt"] = "30",
		["mint"] = "10",
		["rain"] = "1"
	};

	static readonly Dictionary<string, string> FixedValues = new()
	{
		["site"] = "TEST",
		["xdate"] = "1/01/2001",
		["#date"] = "1/01/2001",
		["code"] = "200000"
	};

	static object[] Layout(string name, string separator, string header, string units) =>
		[name, separator, header, units];

	static object[] FirstLayout() => ColumnLayouts().First();

	static (string Name, string Separator, string Header, string Units) Unpack(object[] layout) =>
		((string)layout[0], (string)layout[1], (string)layout[2], (string)layout[3]);

	static string BuildFile(string header, string units, string separator, bool includeUnits = true) =>
		header + "\n" + (includeUnits ? units + "\n" : "") + Rows(header, separator);

	static string Rows(string header, string separator) =>
		string.Join("\n", Enumerable.Range(1, 365).Select(day => Row(header, separator, 2001, day)));

	static string Row(string header, string separator, int year, int day) =>
		string.Join(separator, header.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(column =>
		{
			var key = column.ToLowerInvariant();
			if (key == "year") return year.ToString();
			if (key == "day") return day.ToString();
			return KnownValues.GetValueOrDefault(key) ?? FixedValues.GetValueOrDefault(key) ?? "7.7";
		}));

	static void AssertNear(double expected, double actual, string because, double tolerance = 0.05) =>
		Assert.True(Math.Abs(expected - actual) < tolerance, $"{because}: expected {expected}, got {actual}");
}
