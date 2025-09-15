using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
using Kukushka.ViewModels;
using Kukushka.ViewModels.Authorization;
using Kukushka.Views;
using Kukushka.Views.Authorization;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Kukushka;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        SetTheme("Dark");
    }

    private static IServiceProvider? _serviceProvider;
    public static IServiceProvider ServiceProvider
    => _serviceProvider!.CreateScope().ServiceProvider;

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();

        collection.AddSingleton<RoutingState>();
        
        // ViewModels
        collection.AddSingleton<MainViewModel>();
        collection.AddTransient<MainWindowViewModel>();
        collection.AddTransient<SelectProfileViewModel>();
        collection.AddTransient<CreateProfileViewModel>();
        
        // Views
        
        collection.AddTransient<SelectProfileView>();
        collection.AddTransient<CreateProfileView>();
        
        /////
        collection.AddSingleton<IScreen>(f => f.GetRequiredService<MainViewModel>());
        
        // Creates a ServiceProvider containing services from the provided IServiceCollection
        
        _serviceProvider = collection.BuildServiceProvider();

        var vm = ServiceProvider.GetRequiredService<MainViewModel>();
        
        vm.NavigateTo(_serviceProvider.GetRequiredService<SelectProfileViewModel>());
        
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                desktop.MainWindow = new MainWindow(vm);
                break;
            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = new MainView()
                {
                    DataContext = vm
                };
                break;
        }

        base.OnFrameworkInitializationCompleted();
    }
    
    public void SetTheme(string theme)
    {
        var themeUri = new Uri($"avares://Kukushka/Themes/{theme}Theme.axaml");

        Resources.MergedDictionaries.Clear();
        Resources.MergedDictionaries.Add(new Avalonia.Markup.Xaml.Styling.ResourceInclude(themeUri)
        {
            Source = themeUri
        });
    }
}