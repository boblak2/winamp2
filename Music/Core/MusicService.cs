using Music.Api;
using Music.Api.Api;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using TagLib;
using System.Threading.Channels;

namespace Music.Core;

public class MusicService : IMusic
{

    private MediaPlayer _player;
    private bool _isPaused;
    private DispatcherTimer? _timer;

    public IMusic.PlayerState? State { get; set; } = IMusic.PlayerState.Idle;

    public event EventHandler<ProgressInfo>? Progress_Received;
    public event EventHandler? Track_Ended;

    public MusicService()
    {
        _player = new MediaPlayer();
        _player.MediaEnded += Player_MediaEnded;
        _player.MediaOpened += Player_MediaOpened;
        _player.MediaFailed += Player_MediaFailed;
    }

    private void Player_MediaFailed(object? sender, ExceptionEventArgs e)
    {
        PostMsg("Can not play");
        Stop();
    }

    private void Player_MediaOpened(object? sender, EventArgs e)
    {
        if (_player.HasAudio)
        {
            _timer = new DispatcherTimer() { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += TimerOnTick;
            _timer.Start();
        }
        else
        {
            PostMsg("Track can not be played");
            Stop();
        }
    }

    private void Player_MediaEnded(object? sender, EventArgs e)
    {
        Track_Ended?.Invoke(this, EventArgs.Empty);
    }

    public void Play(string? path)
    {
        if (_isPaused && _player.Source is not null && _player.Source.Equals(path))
        {
            _player.Play();
            State = IMusic.PlayerState.Playing;
        }
        else
        {
            StopTimer();
            if (path is null) return;
            if (!System.IO.File.Exists(path))
            {
                PostMsg("File does not exists");
                Stop();
                return;
            }
            _player.Close();
            _player.Open(new Uri(path));
            _player.Play();
            State = IMusic.PlayerState.Playing;
        }

        _isPaused = false;
    }

    public void Pause()
    {
        if (!_player.CanPause) return;
        if (!_isPaused) 
        {
            _player.Pause();
            State = IMusic.PlayerState.Paused;
            
        }else
        {
            _player.Play();
            State = IMusic.PlayerState.Playing;
        }
           
        _isPaused = !_isPaused;
    }

    public void Stop()
    {
        _player.Stop();
        _isPaused = false;
        State = IMusic.PlayerState.Idle;
        StopTimer();
    }

    /// <summary>
    /// Receive Progress from client
    /// </summary>
    /// <param name="seconds"></param>
    public void SetProgress(int seconds) => _player.Position = TimeSpan.FromSeconds(seconds);

    /// <summary>
    /// Setv volume between [0-1]
    /// </summary>
    /// <param name="volume">volume [0-1]</param>
    public void SetVolume(double volume) => _player.Volume = volume;

    public IMusic.PlayerState? GetPlayerState() => State;


    private void TimerOnTick(object? sender, EventArgs e)
    {
        Progress_Received?.Invoke(this, new ProgressInfo()
        {
            Progress = _player.Position.TotalSeconds,
            Length = _player.NaturalDuration.TimeSpan.TotalSeconds
        });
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

    /// <summary>
    /// Gets duration of track
    /// </summary>
    /// <param name="path">Path to a file</param>
    /// <returns>Duration as TimeSpan or null if duration can not be determin</returns>
    public TimeSpan? GetDuration(string path)
    {
        try
        {
            if (!System.IO.File.Exists(path)) return null;
            using File file = TagLib.File.Create(path);
            return file.Properties.Duration;
        }
        catch (Exception e)
        {
            PostMsg(e.ToString());
            return null;
        }
    }



    private readonly Channel<WAError> _channel = Channel.CreateUnbounded<WAError>();

    private void PostMsg(string msg)
    {
        WAError error = new WAError() { Message  = msg };
        _channel.Writer.TryWrite(error);
    }

    public async IAsyncEnumerable<WAError> PostError()
    {
        await foreach (WAError error in _channel.Reader.ReadAllAsync())
        {
            yield return error;
        }
    }

}
