using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.ReactiveUI;
using Kukushka.ViewModels;
using Kukushka.ViewModels.Authorization;
using Kukushka.ViewModels.Base;
using Kukushka.Views;
using Kukushka.Views.Authorization;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Kukushka;

public class AppViewLocator : ReactiveUI.IViewLocator
{
    private readonly IServiceProvider _serviceProvider = App.ServiceProvider;

    public IViewFor ResolveView<TViewModel>(TViewModel? viewModel, string? contract = null) => viewModel switch
    {
        MainViewModel context => ResolveView<MainView>(context),
        SelectProfileViewModel context => ResolveView<SelectProfileView>(context),
        CreateProfileViewModel context => ResolveView<CreateProfileView>(context),
        _ => throw new ArgumentOutOfRangeException(nameof(viewModel))
    };

    private IViewFor ResolveView<TView>(BaseViewModel baseViewModel)
        where TView : IViewFor
    {
        var view = _serviceProvider.GetRequiredService<TView>();
        view.ViewModel = baseViewModel;
        return view;
    }
}