using System;
using System.Reactive;

namespace Kukushka.ViewModels.Base;

public interface IBaseRoutableViewModel : IBaseViewModel, ReactiveUI.IRoutableViewModel;

public interface IBaseRoutableViewModel<in TParam> : IBaseViewModel, ReactiveUI.IRoutableViewModel
{
    void SetParameter(TParam parameter);
}