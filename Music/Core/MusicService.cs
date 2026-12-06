using Music.Api;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Media;
using System.Windows.Threading;
using TagLib;
//using Windows.Storage;

namespace Music.Core;

public class MusicService : IMusic
{

    private MediaPlayer _player;
    private bool _isPaused;
    private DispatcherTimer? _timer;

    public event EventHandler<string>? Progress_Received;
    public event EventHandler? Track_Ended;

    public MusicService()
    {
        _player = new MediaPlayer();
        _player.MediaEnded += Player_MediaEnded;
    }

    private void Player_MediaEnded(object? sender, EventArgs e)
    {
        Track_Ended?.Invoke(this, EventArgs.Empty);
    }

    public void Play(string? path)
    {
        if (path is null) return;
        _player.Open(new Uri(path));
        _player.Play();

        _isPaused = false;

        StopTimer();
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += TimerOnTick;
        _timer.Start();
    }

    public void Pause()
    {
        if (!_isPaused)
            _player.Pause();
        else
           _player.Play();
        
        _isPaused = !_isPaused;
    }

    public void Stop()
    {
        _player.Stop();
        StopTimer();
    }

    private void TimerOnTick(object? sender, EventArgs e)
    {
        string d = String.Format("{0} / {1}",
            _player.Position.ToString(@"mm\:ss"),
            _player.NaturalDuration.TimeSpan.ToString(@"mm\:ss"));

        Progress_Received?.Invoke(this, d);
    }

    private void StopTimer()
    {
        if(_timer is not null)
        {
            _timer.Stop();
            _timer.Tick -= TimerOnTick;
            _timer = null;
        }
        
    }

    public TimeSpan GetDuration(string path)
    {
        using File file = TagLib.File.Create(path);
        return file.Properties.Duration;
    }
}
