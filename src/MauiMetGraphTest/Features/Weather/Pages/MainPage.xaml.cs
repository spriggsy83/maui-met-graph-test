using System.ComponentModel;
using MauiMetGraphTest.Features.Weather.Drawing;

namespace MauiMetGraphTest.Features.Weather.Pages;

/// <summary>MAUI view for the weather feature. It owns drawing setup and delegates work to the ViewModel.</summary>
public partial class MainPage : ContentPage
{
	readonly ClimateChartDrawable _chart = new();

	public MainPage(MainPageViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
		ChartView.Drawable = _chart;
		viewModel.PropertyChanged += OnViewModelPropertyChanged;
	}

	// GraphicsView is imperative: property changes trigger a manual redraw rather than binding directly.
	void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is nameof(MainPageViewModel.ChartData)
			&& BindingContext is MainPageViewModel viewModel)
		{
			_chart.Data = viewModel.ChartData;
			ChartView.Invalidate();
		}
	}

	void OnExitClicked(object? sender, EventArgs e) => Application.Current?.Quit();
}
