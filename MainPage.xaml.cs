using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace maui_met_graph_test;

public partial class MainPage : ContentPage
{
	// The ".met" filter is only defined for Windows; FilePickerFileType throws on any platform
	// missing from its dictionary, so elsewhere we leave it null and allow any file.
	static readonly PickOptions MetFiles = new()
	{
		PickerTitle = "Open weather file",
		FileTypes = DeviceInfo.Platform == DevicePlatform.WinUI
			? new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
			{
				[DevicePlatform.WinUI] = [".met"]
			})
			: null
	};

	readonly ClimateChartDrawable _chart = new();

	public MainPage()
	{
		InitializeComponent();
		ChartView.Drawable = _chart;
	}

	// Shared by the File menu item and the button.
	async void OnOpenClicked(object? sender, EventArgs e)
	{
		try
		{
			var file = await FilePicker.Default.PickAsync(MetFiles);
			if (file is null) return; // cancelled

			using var reader = new StreamReader(await file.OpenReadAsync());
			_chart.Data = MetParser.Parse(await reader.ReadToEndAsync());
			ChartView.Invalidate();
			ShowStatus(file.FileName, isError: false);
		}
		catch (TaskCanceledException)
		{
			// The picker was opened again while already showing; nothing to do.
		}
		catch (Exception ex)
		{
			_chart.Data = null;
			ChartView.Invalidate();
			ShowStatus(ex is MetParseException ? ex.Message : $"Could not read the file: {ex.Message}", isError: true);
		}
	}

	void OnExitClicked(object? sender, EventArgs e) => Application.Current?.Quit();

	void ShowStatus(string message, bool isError)
	{
		StatusLabel.Text = message;
		StatusLabel.TextColor = isError ? Colors.Firebrick : Colors.Gray;
	}
}
