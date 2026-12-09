namespace MauiMetGraphTest.Features.Weather.Services;

/// <summary>The selected file name and text content returned by the platform file picker.</summary>
public sealed record MetFileData(string FileName, string Text);

/// <summary>Provides platform-specific file selection behind a testable application-service boundary.</summary>
public interface IMetFileService
{
	/// <summary>Returns the selected file, or <see langword="null"/> when the user cancels.</summary>
	Task<MetFileData?> OpenAsync();
}
