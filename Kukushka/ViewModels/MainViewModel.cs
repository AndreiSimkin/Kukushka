using System;
using Kukushka.ViewModels.Base;
using ReactiveUI;

namespace Kukushka.ViewModels;

public class MainViewModel : BaseViewModel, IScreen
{
    public RoutingState Router { get; } = new();

    public void NavigateTo(IBaseRoutableViewModel viewModel)
        => Router.Navigate.Execute(viewModel);
}