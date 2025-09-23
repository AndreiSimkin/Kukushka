namespace Kukushka.ViewModels.Base;

public interface IBaseViewModel
{
    void NavigateTo<TViewModel>() where  TViewModel : IBaseRoutableViewModel;
    
    void NavigateTo<TViewModel, TParam>(TParam param) where TViewModel : IBaseRoutableViewModel<TParam>;
}