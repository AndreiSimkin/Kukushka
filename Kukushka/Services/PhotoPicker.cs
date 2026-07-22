using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;

namespace Kukushka.Services;

public class PhotoPicker(IWindowService windowService) : IPhotoPicker
{
    public async Task<IStorageFile?> PickPhotoAsync()
    {
        var window = windowService.GetMainWindow();
        var topLevel = TopLevel.GetTopLevel(window);
        if (topLevel == null)
            return null;

        var result = await topLevel.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions()
            {
                AllowMultiple = false,
                FileTypeFilter = [FilePickerFileTypes.ImageJpg, FilePickerFileTypes.ImagePng]
            });

        return result.FirstOrDefault();
    }
}