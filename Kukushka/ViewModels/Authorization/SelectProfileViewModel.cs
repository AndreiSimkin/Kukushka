using System;
using System.Diagnostics;
using System.Reactive;
using ReactiveUI;

namespace Kukushka.ViewModels.Authorization;

public class SelectProfileViewModel : RoutableViewModel
{
    // public SelectProfileViewModel() { /* for axaml */ }
    public ReactiveCommand<Unit, Unit>? CreateProfileCommand { get; }

    public SelectProfileViewModel()
    {
        CreateProfileCommand = ReactiveCommand.Create(NavigateTo<CreateProfileViewModel>); 
    }
}