using System.Collections.ObjectModel;
using Avalonia.Media.Imaging;
using Kukushka.ViewModels.Base;
using ReactiveUI;

namespace Kukushka.ViewModels.Authorization.Cells;

public class SelectableUserCellModel : BaseViewModel
{
    private Bitmap? _profilePhoto;
    private string? _userName;
    
    public bool IsNew { get; init; }
    
    public Bitmap? ProfilePhoto
    {
        get => _profilePhoto;
        set => this.RaiseAndSetIfChanged(ref _profilePhoto, value);
    }
    
    public string? UserName
    {
        get => _userName;
        set => this.RaiseAndSetIfChanged(ref _userName, value);
    }
}