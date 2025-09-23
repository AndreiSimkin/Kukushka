using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Kukushka.Views.Authorization.Cells;

namespace Kukushka.Views.Common.Controls;

public partial class ChooseUserPhotoCell : UserControl
{
    public ChooseUserPhotoCell()
    {
        InitializeComponent();
    }
    
    public static readonly StyledProperty<ICommand> CommandProperty =
        AvaloniaProperty.Register<SelectableUserCell, ICommand>(nameof(Command));
    
    public ICommand Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }
    
    
    
    public static readonly StyledProperty<Bitmap> ProfilePhotoProperty =
        AvaloniaProperty.Register<SelectableUserCell, Bitmap>(nameof(ProfilePhoto));
    
    public Bitmap ProfilePhoto
    {
        get => GetValue(ProfilePhotoProperty);
        set => SetValue(ProfilePhotoProperty, value);
    }
}