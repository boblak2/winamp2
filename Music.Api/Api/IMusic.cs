using Music.Api.Api;
using System;
using System.Collections.Generic;
using System.Text;

namespace Music.Api;

public interface IMusic
{
    public enum PlayerState
    {
        Idle,
        Playing,
        Paused
    }

    public IMusic.PlayerState? State { get; set; }

    void Play(string? path);
    void Pause();
    void Stop();

    TimeSpan? GetDuration(string path);
    PlayerState? GetPlayerState();
    void SetProgress(int seconds);
    void SetVolume(double volume);

    public event EventHandler<ProgressInfo>? Progress_Received;
    public event EventHandler? Track_Ended;
    public IAsyncEnumerable<WAError> PostError();
}
