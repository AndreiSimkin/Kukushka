using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.ReactiveUI;
using Kukushka.ViewModels;

namespace Kukushka.Views;

public partial class MainView : ReactiveUserControl<MainViewModel>
{
    public MainView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}