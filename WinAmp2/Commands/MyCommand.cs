using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace WinAmp2.Commands;

internal class MyCommand : ICommand
{
    public event EventHandler? CanExecuteChanged;

    private Action<object>? _action;

    public MyCommand(Action<object>? act)
    {
        _action = act;
    }

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        _action?.Invoke(parameter);
    }
}
