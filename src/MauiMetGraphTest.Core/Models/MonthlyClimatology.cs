namespace MauiMetGraphTest.Core.Models;

/// <summary>
/// Long-term monthly summary of a daily weather record.
/// All three arrays use January at index 0 through December at index 11.
/// </summary>
/// <param name="RainMm">Mean monthly rainfall total, mm.</param>
/// <param name="MaxTempC">Mean daily maximum temperature, °C.</param>
/// <param name="MinTempC">Mean daily minimum temperature, °C.</param>
public sealed record MonthlyClimatology(
	int FirstYear,
	int LastYear,
	double[] RainMm,
	double[] MaxTempC,
	double[] MinTempC);
