using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MauiMetGraphTest.Core.Models;
using MauiMetGraphTest.Core.Parsing;
using MauiMetGraphTest.Features.Weather.Services;
using Microsoft.Maui.Graphics;

namespace MauiMetGraphTest.Features.Weather.Pages;

/// <summary>
/// Coordinates file selection, parsing, status presentation, and chart data for the weather page.
/// </summary>
public sealed class MainPageViewModel : INotifyPropertyChanged
{
	readonly IMetFileService _metFileService;
	MonthlyClimatology? _chartData;
	string _statusText = "Open a weather file to see its monthly rainfall and temperature.";
	Color _statusColor = Colors.Gray;

	public MainPageViewModel(IMetFileService metFileService)
	{
		_metFileService = metFileService;
		// Keep parsing and file-picker exceptions out of the XAML code-behind.
		OpenCommand = new Command(async () => await OpenAsync());
	}

	public ICommand OpenCommand { get; }

	public MonthlyClimatology? ChartData
	{
		get => _chartData;
		private set => SetProperty(ref _chartData, value);
	}

	public string StatusText
	{
		get => _statusText;
		private set => SetProperty(ref _statusText, value);
	}

	public Color StatusColor
	{
		get => _statusColor;
		private set => SetProperty(ref _statusColor, value);
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	async Task OpenAsync()
	{
		try
		{
			var file = await _metFileService.OpenAsync();
			if (file is null)
				return;

			ChartData = MetParser.Parse(file.Text);
			SetStatus(file.FileName, isError: false);
		}
		catch (TaskCanceledException)
		{
		}
		catch (Exception ex)
		{
			ChartData = null;
			SetStatus(ex is MetParseException
				? ex.Message
				: $"Could not read the file: {ex.Message}", isError: true);
		}
	}

	void SetStatus(string message, bool isError)
	{
		StatusText = message;
		StatusColor = isError ? Colors.Firebrick : Colors.Gray;
	}

	bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
			return false;

		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		return true;
	}
}
