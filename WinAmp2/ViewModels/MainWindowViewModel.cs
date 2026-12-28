using Microsoft.Win32;
using Music.Api;
using Music.Api.Api;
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
using TagLib.Ape;
using WinAmp2.Commands;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WinAmp2.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    private IMusic _music;
    private StorageService _storageService;
    private bool _isDrag = false;

    public MainWindowViewModel(IMusic music, StorageService str)
    {
        Status = "working on it";

        _music = music;
        _storageService = str;


        _storageService.Database.EnsureCreated();

        MyItems = new ObservableCollection<MediaItem>();

        _storageService.MediaItems.ToList().ForEach(m => MyItems.Add(m));
        WAVolume? vol = _storageService.Volume.FirstOrDefault();
        Volume = vol?.Volume ?? 1;

        PlayCommand = new MyCommand(o =>
        {
            Play();
        });

        PauseCommand = new MyCommand(o => 
        {
            if (MyItems.Any(i => i.IsPlaying == true)) _music.Pause();
        });

        StopCommand = new MyCommand(o => {
            _music.Stop();
            Progress = 0;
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

                //Add index
                MyItems.ToList().ForEach(i => i.Index = $"{MyItems.IndexOf(i) + 1}.");
            }
            //dev test3
        });

        ClearCommand = new MyCommand(o => 
        {
            MyItems.Clear();
            _storageService.MediaItems.ToList().ForEach(it => _storageService.Remove(it));
            _storageService.SaveChanges();
            _music.Stop();
        });

        DragStartedCommand = new MyCommand(o =>
        {
            _isDrag = true;
        });

        DragCompletedCommand = new MyCommand(o =>
        {
            _isDrag = false;
            _music.SetProgress(Progress);
        });

        DragVolumeCompletedCommand = new MyCommand(o => 
        {
            //We save after slider is set.
            WAVolume? vol = _storageService.Volume.FirstOrDefault();
            if (vol is null)
                _storageService.Volume.Add(new WAVolume() { Volume = Volume });
            else
                vol.Volume = Volume;
            
            _storageService.SaveChanges();
        });



        _music.Progress_Received += Music_Progress_Received;
        _music.Track_Ended += Music_Track_Ended;


        //Subscribe for errors
        Task.Run(() => SubscribeErrors());
    }

    private void Music_Track_Ended(object? sender, EventArgs e) => MoveTrack(true);

    private void Music_Progress_Received(object? sender, ProgressInfo p)
    {
        HudInfo = String.Format("{0} / {1}",
            TimeSpan.FromSeconds(p.Progress).ToString(@"mm\:ss"),
            TimeSpan.FromSeconds(p.Length).ToString(@"mm\:ss"));

        //Update if slider is not being dragged
        if(!_isDrag)
            Progress = (int)p.Progress;
    }

    private async Task SubscribeErrors()
    {
        await foreach (var err in _music.PostError())
        {
            MessageBox.Show(err.Message);
        }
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

    private int _progress;
    public int Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value, nameof(Progress));
    }
    private double? _trackLength;
    public double? TrackLength
    {
        get => _trackLength;
        set => SetProperty(ref _trackLength, value, nameof(TrackLength));
    }

    private double _volume;
    public double Volume
    {
        get => _volume;
        set
        {
            SetProperty(ref _volume, value, nameof(Volume));
            _music.SetVolume(Volume);
        }
    }

    public ICommand PlayCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand ForwardCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand LoadCommand { get; }
    public ICommand ClearCommand { get; }
    //Slider
    public ICommand DragStartedCommand { get; }
    public ICommand DragCompletedCommand { get; }
    public ICommand DragVolumeCompletedCommand { get; }


    private void MoveTrack(bool isForward)
    {
        //if (SelectedItem is null) return;
        //int index = MyItems.ToList().IndexOf(SelectedItem);
        //int index = MyItems.ToList().IndexOf(SelectedItem);
        MediaItem? current = MyItems.Where(i => i.IsPlaying == true).FirstOrDefault();
        if (current is null) return;
        int index = MyItems.ToList().IndexOf(current);
        if (isForward)
        {
            if (index < MyItems.Count - 1) 
            { 
                index++;
                SelectedItem = MyItems[index];
                Play();
            }
        }
        else
        {
            if (index > 0) 
            {
                index--;
                SelectedItem = MyItems[index];
                Play();
            }
        }
    }

    private Task Play()
    {
        //if (SelectedItem is null) return Task.CompletedTask;
        if (SelectedItem is null)
        {
            SelectedItem = MyItems.Where(i => i.IsPlaying == true).FirstOrDefault();
            if (SelectedItem is null) return Task.CompletedTask;
        }

        if (_music.State == IMusic.PlayerState.Paused)
        {
            MediaItem? item = MyItems.Where(i => i.IsPlaying == true).FirstOrDefault();
            if (item is null) return Task.CompletedTask;
            _music.Play(item?.Path); //Resume playing
            //_music.Play(_selectedItem?.Path); //Resume playing
        }
        else
        {
            MyItems.ToList().ForEach(i => i.IsPlaying = false);
            SelectedItem.IsPlaying = true;
            _storageService.SaveChanges();
            Status = SelectedItem.Name;
            Progress = 0;
            _music.Play(SelectedItem.Path);
            TimeSpan? ts = _music.GetDuration(SelectedItem.Path!);
            TrackLength = ts?.TotalSeconds ?? 0;
        }
        
        return Task.CompletedTask;
    }

}
