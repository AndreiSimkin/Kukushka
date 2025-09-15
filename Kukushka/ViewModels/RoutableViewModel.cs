using System;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Kukushka.ViewModels;

public class RoutableViewModel: BaseViewModel, IRoutableViewModel
{
    protected RoutableViewModel()
    {
        ServiceProvider = App.ServiceProvider;
        HostScreen = ServiceProvider.GetRequiredService<IScreen>();
    }
    
    // Reference to IScreen that owns the routable view model.
    public IScreen HostScreen { get; }
    protected IServiceProvider ServiceProvider { get; }

    // Unique identifier for the routable view model.
    public string UrlPathSegment { get; } = Guid.NewGuid().ToString().Substring(0, 5);

    protected void NavigateTo<TViewModel>() where  TViewModel : RoutableViewModel
    {
        HostScreen?.Router.Navigate.Execute(ServiceProvider.GetRequiredService<TViewModel>());
    }
}