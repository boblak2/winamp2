using Music.Api;
using Music.Core;

namespace Music.Tests;

public class UnitTest1
{

    private MusicService _music;

    public UnitTest1()
    {
        _music = new MusicService();
    }



    [Fact]
    public void TestDuration_ReturnTimeSpan()
    {
        string path = @"C:\Users\blazo\Desktop\WeekendCrap\mpTres\Dropkick Murphys - The State Of Massachusetts [Official Music Video] - ADA.mp3";

        TimeSpan? result = _music.GetDuration(path);

        double expectedSeconds = 240;

        Assert.NotNull(result);
        Assert.IsType<TimeSpan>(result);
        Assert.NotStrictEqual(expectedSeconds, result.Value.TotalSeconds);
    }

    [Fact]
    public void TestPlayerState_ReturnsIdle()
    {
        IMusic.PlayerState? result = _music.GetPlayerState();
        IMusic.PlayerState expected = IMusic.PlayerState.Idle;

        Assert.NotNull(result);
        Assert.IsType<IMusic.PlayerState>(result);
        Assert.Equal(expected, result);
    }

}
