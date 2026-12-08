using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace WinAmp2.Views;

public static class SliderDragBehavior
{
    public static readonly DependencyProperty DragStartedCommandProperty =
        DependencyProperty.RegisterAttached("DragStartedCommand", typeof(ICommand), typeof(SliderDragBehavior),
            new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty DragCompletedCommandProperty =
        DependencyProperty.RegisterAttached("DragCompletedCommand", typeof(ICommand), typeof(SliderDragBehavior),
            new PropertyMetadata(null, OnCommandChanged));

    public static ICommand GetDragStartedCommand(DependencyObject obj) => (ICommand)obj.GetValue(DragStartedCommandProperty);
    public static void SetDragStartedCommand(DependencyObject obj, ICommand value) => obj.SetValue(DragStartedCommandProperty, value);

    public static ICommand GetDragCompletedCommand(DependencyObject obj) => (ICommand)obj.GetValue(DragCompletedCommandProperty);
    public static void SetDragCompletedCommand(DependencyObject obj, ICommand value) => obj.SetValue(DragCompletedCommandProperty, value);

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Slider slider) return;

        slider.RemoveHandler(Thumb.DragStartedEvent, (DragStartedEventHandler)OnDragStarted);
        slider.RemoveHandler(Thumb.DragCompletedEvent, (DragCompletedEventHandler)OnDragCompleted);

        slider.AddHandler(Thumb.DragStartedEvent, (DragStartedEventHandler)OnDragStarted);
        slider.AddHandler(Thumb.DragCompletedEvent, (DragCompletedEventHandler)OnDragCompleted);
    }

    private static void OnDragStarted(object sender, DragStartedEventArgs e)
    {
        if (sender is DependencyObject d && GetDragStartedCommand(d) is ICommand cmd && cmd.CanExecute(null))
            cmd.Execute(null);
    }

    private static void OnDragCompleted(object sender, DragCompletedEventArgs e)
    {
        if (sender is DependencyObject d && GetDragCompletedCommand(d) is ICommand cmd && cmd.CanExecute(null))
            cmd.Execute(null);
    }
}
