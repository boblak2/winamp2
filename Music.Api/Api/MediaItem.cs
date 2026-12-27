using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Music.Api;

public class MediaItem : INotifyPropertyChanged
{
    public int Id { get; set; }
    public string? Index { get; set; }
    public string? Name {  get; set; }
    public string? Path {  get; set; }
    public TimeSpan? Duration { get; set; }

    public string? Display => Duration?.ToString(@"mm\:ss");

    private bool? _isPlaying;
    public bool? IsPlaying
    {
        get => _isPlaying;
        set
        {
            _isPlaying = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPlaying)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
