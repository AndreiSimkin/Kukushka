using System;
using Kukushka.ViewModels.Authorization;
using ReactiveUI;

namespace Kukushka.ViewModels;

public class MainViewModel : BaseViewModel, IScreen
{
    public RoutingState Router { get; } = new RoutingState();

    public void NavigateTo(RoutableViewModel viewModel)
        => Router.Navigate.Execute(viewModel);
}