using System;
using System.Collections.Generic;
using System.Text;

namespace Music.Api;

public class MediaItem
{
    public int Id { get; set; }
    public string? Name {  get; set; }
    public string? Path {  get; set; }
    public TimeSpan? Duration { get; set; }

    public string? Display => Duration?.ToString(@"mm\:ss");
}
