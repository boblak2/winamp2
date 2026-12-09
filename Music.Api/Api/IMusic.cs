using Music.Api.Api;
using System;
using System.Collections.Generic;
using System.Text;

namespace Music.Api;

public interface IMusic
{
    void Play(string? path);
    void Pause();
    void Stop();

    TimeSpan GetDuration(string path);
    public void SetProgress(int seconds);
    public void SetVolume(double volume);

    //public event EventHandler<string>? Progress_Received;
    public event EventHandler<ProgressInfo>? Progress_Received;
    public event EventHandler? Track_Ended;
}
