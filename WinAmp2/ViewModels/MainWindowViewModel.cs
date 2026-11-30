using Microsoft.Win32;
using Music.Api;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using WinAmp2.Commands;

namespace WinAmp2.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    private IMusic _music;

    public MainWindowViewModel(IMusic music)
    {
        Status = "working on it";

        _music = music;

        MyItems = new ObservableCollection<MediaItem>()
        {
            new MediaItem(){Name = "Lol", Path = "/neki/neki"},
            new MediaItem(){Name = "Lol", Path = "/neki/neki"},
            new MediaItem(){Name = "Lol", Path = "/neki/neki"},
            new MediaItem(){Name = "Lol", Path = "/neki/neki"},
        };

        PlayCommand = new MyCommand(o =>
        {
            MessageBox.Show("Playing");
            _music.Play(SelectedItem?.Path);

        });

        PauseCommand = new MyCommand(o => 
        {
            _music.Pause();
        });
        StopCommand = new MyCommand(o => {
            _music.Stop();
        });

        _music.Progress_Received += Music_Progress_Received;
        

        LoadCommand = new MyCommand(o => 
        {
            OpenFileDialog ofd = new OpenFileDialog();
            //ofd.Filter = "Image files (*.png;*.jpeg)|*.png;*.jpeg|All files (*.*)|*.*";
            ofd.Filter = "All files (*.*)|*.*";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            ofd.Multiselect = true;
            if (ofd.ShowDialog() == true)
            {
                //Debug.WriteLine(ofd.FileName);
                foreach (string el in ofd.FileNames)
                {
                    Debug.WriteLine(el);
                    string[] paths = el.Split('\\');
                    MediaItem item = new MediaItem();
                    item.Name = paths.LastOrDefault();
                    item.Path = el;
                    MyItems.Add(item);
                }
            }
        });
    }

    private void Music_Progress_Received(object? sender, string e)
    {
        Status = e;
    }

    private string? _status;
    public string? Status
    {
        get => _status;
        set => SetProperty(ref _status, value, nameof(Status));
    }

    public ObservableCollection<MediaItem> MyItems { get; }

    private MediaItem? _selectedItem;
    public MediaItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value, nameof(SelectedItem));
    }


    public ICommand PlayCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand LoadCommand { get; }

}
