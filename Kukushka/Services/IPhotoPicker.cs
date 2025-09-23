using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace Kukushka.Services;

public interface IPhotoPicker
{
    Task<IStorageFile?> PickPhotoAsync();
}