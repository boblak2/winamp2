using Microsoft.Win32;
using Music.Api;
using Storage;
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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WinAmp2.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    private IMusic _music;
    private StorageService _storageService;

    public MainWindowViewModel(IMusic music, StorageService str)
    {
        Status = "working on it";

        _music = music;
        _storageService = str;

        _storageService.Database.EnsureCreated();

        MyItems = new ObservableCollection<MediaItem>();

        _storageService.MediaItems.ToList().ForEach(m => MyItems.Add(m));

        PlayCommand = new MyCommand(o =>
        {
            Play();
        });

        PauseCommand = new MyCommand(o => 
        {
            _music.Pause();
        });

        StopCommand = new MyCommand(o => {
            _music.Stop();
        });

        ForwardCommand = new MyCommand(o =>
        {
            MoveTrack(true);
        });

        BackCommand = new MyCommand(o => 
        {
            MoveTrack(false);
        });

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
                    item.Duration = _music.GetDuration(el);
                    MyItems.Add(item);

                    _storageService.MediaItems.Add(item);
                    _storageService.SaveChanges();
                }
            }
        });

        ClearCommand = new MyCommand(o => 
        {
            MyItems.Clear();
            _storageService.MediaItems.ToList().ForEach(it => _storageService.Remove(it));
            _storageService.SaveChanges();
            _music.Stop();
        });


        _music.Progress_Received += Music_Progress_Received;
        _music.Track_Ended += Music_Track_Ended;
    }

    private void Music_Track_Ended(object? sender, EventArgs e) => MoveTrack(true);

    private void Music_Progress_Received(object? sender, string e)
    {
        HudInfo = e;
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

    private string? _hudInfo;
    public string? HudInfo
    {
        get => _hudInfo;
        set => SetProperty(ref _hudInfo, value, nameof(HudInfo));
    }

    public ICommand PlayCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand ForwardCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand LoadCommand { get; }
    public ICommand ClearCommand { get; }


    private void MoveTrack(bool isForward)
    {
        if (SelectedItem is null) return;
        int index = MyItems.ToList().IndexOf(SelectedItem);
        if (isForward)
        {
            if (index < MyItems.Count - 1) index++;
        }
        else
        {
            if (index > 0) index--;
        }

        SelectedItem = MyItems[index];
        Play();
    }

    private Task Play()
    {
        if(SelectedItem is null) return Task.CompletedTask;
        Status = SelectedItem.Name;
        _music.Play(SelectedItem.Path);
        return Task.CompletedTask;
    }

}
