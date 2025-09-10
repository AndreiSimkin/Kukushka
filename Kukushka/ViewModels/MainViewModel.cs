using System;

namespace Kukushka.ViewModels;

public class MainViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";

    public MainViewModel()
    {
        
    }
}