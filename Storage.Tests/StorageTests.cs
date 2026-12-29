using Music.Api;

namespace Storage.Tests;

public class StorageTests
{

    private StorageService _storage;
    private MediaItem _mediaItem;
    
    public StorageTests()
    {
        _storage = new StorageService();
        _storage.Database.EnsureCreated();

        _mediaItem = new MediaItem()
        {
            Name = "Test",
            Path = "/some/path",
            Duration = TimeSpan.FromSeconds(1),
            IsPlaying = false
        };
    }


    [Fact]
    public void AddItem_ReturnsMediaitem()
    {

        _storage.MediaItems.Add(_mediaItem);
        _storage.SaveChanges();

        MediaItem? result = _storage.MediaItems.Where(i => i.Name.Equals(_mediaItem.Name)).FirstOrDefault();

        Assert.NotNull(result);
        Assert.IsType<MediaItem>(result);
        Assert.Equal(_mediaItem.Name, result.Name);
        Assert.Equal(_mediaItem, result);
    }

    [Fact]
    public void UpdateItem_ReturnsMediaitem()
    {

        MediaItem? item = _storage.MediaItems.Where(i => i.Name.Equals(_mediaItem.Name)).FirstOrDefault();
        item?.Path = "/new/path";
        _storage.MediaItems.Update(item);
        _storage.SaveChanges();

        MediaItem? result = _storage.MediaItems.Where(it => it.Name == _mediaItem.Name).FirstOrDefault();

        Assert.NotNull(result);
        Assert.IsType<MediaItem>(result);
        Assert.Equal(item.Path, result.Path);
        Assert.Equal(item, result);
    }

    [Fact]
    public void DeleteItem_ReturnsMediaitem()
    {
        var items = _storage.MediaItems.Where(i => i.Name.Equals(_mediaItem.Name)).ToArray();
        _storage.MediaItems.RemoveRange(items);
        int rowsAffected = _storage.SaveChanges();

        MediaItem? result = _storage.MediaItems.Where(it => it.Name == _mediaItem.Name).FirstOrDefault();

        Assert.Null(result);
        
    }

}
