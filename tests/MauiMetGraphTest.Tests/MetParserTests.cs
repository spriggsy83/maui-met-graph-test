using MauiMetGraphTest.Core.Parsing;
using Xunit;

namespace MauiMetGraphTest.Tests;

public class MetParserTests
{
	private const string Header =
		"!Title = test\n" +
		"[weather.met.weather]\n" +
		"site year day radn maxt mint rain evap\n" +
		"() () () (MJ/m^2) (oC) (oC) (mm) (mm)\n";

	[Fact]
	public void Parse_averagesRainAcrossYearsAndTemperatureAcrossDays()
	{
		var text = Header + SyntheticYear(2001, 365, 30, 10, 1) + "\n" +
				   SyntheticYear(2002, 365, 20, 0, 3);

		var result = MetParser.Parse(text);

		Assert.Equal(2001, result.FirstYear);
		Assert.Equal(2002, result.LastYear);
		Assert.Equal(62, result.RainMm[0], precision: 8);
		Assert.Equal(25, result.MaxTempC[0], precision: 8);
		Assert.Equal(5, result.MinTempC[0], precision: 8);
	}

	[Theory]
	[InlineData(2000, 366, 29)]
	[InlineData(2001, 365, 28)]
	public void Parse_placesDaySixtyInTheCorrectMonth(int year, int days, double februaryRain)
	{
		var result = MetParser.Parse(Header + SyntheticYear(year, days, 20, 10, 1));

		Assert.Equal(februaryRain, result.RainMm[1], precision: 8);
	}

	[Fact]
	public void Parse_usesColumnNamesRegardlessOfOrderAndCase()
	{
		var rows = string.Join("\n", Enumerable.Range(1, 365)
			.Select(day => $"2 4 6 {day} 2001"));

		var result = MetParser.Parse("Rain MinT MaxT Day Year\n" + rows);

		Assert.Equal(62, result.RainMm[0], precision: 8);
		Assert.Equal(6, result.MaxTempC[0], precision: 8);
		Assert.Equal(4, result.MinTempC[0], precision: 8);
	}

	[Fact]
	public void Parse_throwsForMissingColumnsAndIncompleteYear()
	{
		var missingColumn = Assert.Throws<MetParseException>(
			() => MetParser.Parse("site year day maxt mint\n() () () () ()\n"));
		Assert.Contains("rain", missingColumn.Message);

		Assert.Throws<MetParseException>(
			() => MetParser.Parse(Header + SyntheticYear(2001, 10, 30, 10, 1)));
	}

	private static string SyntheticYear(int year, int days, int maxTemp, int minTemp, int rain) =>
		string.Join("\n", Enumerable.Range(1, days)
			.Select(day => $"TEST {year} {day} 20.0 {maxTemp} {minTemp} {rain} 5.0"));
}
