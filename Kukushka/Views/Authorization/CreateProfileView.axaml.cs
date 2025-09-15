using Avalonia.Controls;
using Avalonia.ReactiveUI;
using Kukushka.ViewModels.Authorization;

namespace Kukushka.Views.Authorization;

public partial class CreateProfileView : ReactiveUserControl<CreateProfileViewModel>
{
    public CreateProfileView()
    {
        InitializeComponent();
    }
}