using System;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Kukushka.ViewModels.Base;

public abstract class BaseViewModel : ReactiveObject, IBaseViewModel
{
    protected BaseViewModel()
    {
        HostScreen = this as IScreen ?? ServiceProvider.GetRequiredService<IScreen>();
    }
    
    protected IServiceProvider ServiceProvider { get; } = App.ServiceProvider;
    
    // Reference to IScreen that owns the routable view model.
    public IScreen HostScreen { get; }
    
    public void NavigateTo<TViewModel>() where TViewModel : IBaseRoutableViewModel
    {
        var viewModel = ServiceProvider.GetRequiredService<TViewModel>();
        HostScreen?.Router.Navigate.Execute(viewModel);
    }

    public void NavigateTo<TViewModel, TParam>(TParam parameter) where TViewModel : IBaseRoutableViewModel<TParam>
    {
        var viewModel = ServiceProvider.GetRequiredService<TViewModel>();
        viewModel.SetParameter(parameter);
        HostScreen.Router.Navigate.Execute(viewModel);
    }
}