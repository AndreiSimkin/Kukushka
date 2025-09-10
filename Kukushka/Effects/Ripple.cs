using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Animation;
using System;
using System.Threading;
using Avalonia.Animation.Easings;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Styling;

namespace Kukushka.Effects;

public class Ripple : ContentControl
{
    private Canvas? _rippleCanvas;
    private Ellipse? _ripple;
    private CancellationTokenSource? _cancellationTokenSource;
    private readonly Easing _easing = new SineEaseInOut();

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _rippleCanvas = e.NameScope.Find<Canvas>("PART_RippleCanvas");

        AddHandler(PointerPressedEvent, OnPointerPressed, Avalonia.Interactivity.RoutingStrategies.Tunnel);
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_cancellationTokenSource != null)
            return;
        
        if (_rippleCanvas == null)
            return;

        var point = e.GetPosition(this);
        
        double centerX = point.X;
        double centerY = point.Y;

        _ripple = new Ellipse
        {
            Width = 0,
            Height = 0,
            Fill = new SolidColorBrush(Color.FromArgb(128, 0, 0, 0)),
            Opacity = 0.5
        };

        Canvas.SetLeft(_ripple, centerX);
        Canvas.SetTop(_ripple, centerY);

        _rippleCanvas.Children.Add(_ripple);

        var maxRadius = Math.Max(Bounds.Width, Bounds.Height) * 2;
        
        var opacityAnimation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(250),
            Easing = _easing,
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0),
                    Setters =
                    {
                        new Setter(Ellipse.OpacityProperty, 0.1d)
                    }
                },
                new KeyFrame
                {
                    Cue = new Cue(1),
                    Setters =
                    {
                        new Setter(Ellipse.OpacityProperty, 0.5d)
                    }
                }
            }
        };
        
        var expansionAnimation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(500),
            FillMode = FillMode.Forward,
            Easing = _easing,
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0),
                    Setters =
                    {
                        new Setter(Canvas.LeftProperty, centerX),
                        new Setter(Canvas.TopProperty, centerY),
                        new Setter(Ellipse.WidthProperty, 0d),
                        new Setter(Ellipse.HeightProperty, 0d),
                    }
                },
                new KeyFrame
                {
                    Cue = new Cue(1),
                    Setters =
                    {
                        new Setter(Canvas.LeftProperty, centerX - maxRadius / 2),
                        new Setter(Canvas.TopProperty, centerY - maxRadius / 2),
                        new Setter(Ellipse.WidthProperty, maxRadius),
                        new Setter(Ellipse.HeightProperty, maxRadius),
                    }
                }
            }
        };

        _cancellationTokenSource = new CancellationTokenSource();
        expansionAnimation.RunAsync(_ripple);
        opacityAnimation.RunAsync(_ripple, _cancellationTokenSource.Token);
    }

    protected override async void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_ripple == null)
            return;
        
        var ripple = _ripple;
        
        var animation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(500),
            Easing = _easing,
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0),
                    Setters =
                    {
                        new Setter(Ellipse.OpacityProperty, _ripple.Opacity)
                    }
                },
                new KeyFrame
                {
                    Cue = new Cue(1),
                    Setters =
                    {
                        new Setter(Ellipse.OpacityProperty, 0d)
                    }
                }
            }
        };
        
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource = null;
        _ripple.Opacity = 0d;
        await animation.RunAsync(ripple);
        _rippleCanvas?.Children.Remove(ripple);

    }
}
