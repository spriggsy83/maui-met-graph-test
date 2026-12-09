using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;

namespace MauiMetGraphTest.Features.Weather.Services;

/// <summary>Uses the MAUI file picker and reads the selected weather file into memory.</summary>
public sealed class MetFileService : IMetFileService
{
	static readonly PickOptions MetFileOptions = new()
	{
		PickerTitle = "Open weather file",
		FileTypes = DeviceInfo.Platform == DevicePlatform.WinUI
			? new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
			{
				[DevicePlatform.WinUI] = [".met"]
			})
			: null
	};

	public async Task<MetFileData?> OpenAsync()
	{
		var file = await FilePicker.Default.PickAsync(MetFileOptions);
		if (file is null)
			return null;

		await using var stream = await file.OpenReadAsync();
		using var reader = new StreamReader(stream);
		return new MetFileData(file.FileName, await reader.ReadToEndAsync());
	}
}
