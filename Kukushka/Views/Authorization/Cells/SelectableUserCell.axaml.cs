using System.Diagnostics;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace Kukushka.Views.Authorization.Cells;

public partial class SelectableUserCell : UserControl
{
    public SelectableUserCell()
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
}