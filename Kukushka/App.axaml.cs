using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
using Kukushka.Data.Entities;
using Kukushka.Data.Repositories;
using Kukushka.Data.Repositories.Base;
using Kukushka.Services;
using Kukushka.ViewModels;
using Kukushka.ViewModels.Authorization;
using Kukushka.Views;
using Kukushka.Views.Authorization;
using LiteDB;
using LiteDB.Async;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using SQLite;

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
        
        // Services
        
        collection.AddSingleton<IPhotoPicker, PhotoPicker>();
        collection.AddSingleton<IWindowService, WindowService>();
        
        // DataBase
        
        collection.AddTransient<ISQLiteAsyncConnection, SQLiteAsyncConnection>(x
            => new SQLiteAsyncConnection("data.db"));
        
        collection.AddTransient<ILiteDatabaseAsync, LiteDatabaseAsync>(x
            => new LiteDatabaseAsync("files.db"));

        collection.AddSingleton<IRepository<ProfileEntity>, ProfilesRepository>();
        collection.AddSingleton<ImagesRepository>();
        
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