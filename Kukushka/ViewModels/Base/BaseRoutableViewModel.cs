using System;
using System.Reactive;
using System.Reactive.Linq;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Kukushka.ViewModels.Base;

public abstract class BaseRoutableViewModel: BaseViewModel, IBaseRoutableViewModel
{
    // Unique identifier for the routable view model.
    public string UrlPathSegment { get; } = Guid.NewGuid().ToString().Substring(0, 5);
}

public abstract class BaseRoutableViewModel<TParam> : BaseRoutableViewModel,  IBaseRoutableViewModel<TParam>
{
    public abstract void SetParameter(TParam parameter);
}