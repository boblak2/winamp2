using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace WinAmp2.ViewModels;

public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetProperty<T>(ref T storage, T value, string name)
    {
        storage = value;
        var args = new PropertyChangedEventArgs(name);
        PropertyChanged?.Invoke(this, args);
    }

}
