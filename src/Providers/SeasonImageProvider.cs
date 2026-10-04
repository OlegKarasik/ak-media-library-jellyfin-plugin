using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.IO;

public class SeasonImageProvider : ILocalImageProvider
{
  public string Name => "AK-Media-Library";

  public bool Supports(
    BaseItem item)
  {
    return item is Season;
  }

  public IEnumerable<LocalImageInfo> GetImages(
    BaseItem item, 
    IDirectoryService directoryService)
  {
    var files = directoryService.GetFileSystemEntries(item.Path);

    var result = new List<LocalImageInfo>();

    var image = files.FirstOrDefault(i => MediaConstants.SeasonImages.Contains(i.Name));
    if (image is not null)
    {
      result.Add(
        new LocalImageInfo
        {
          FileInfo = image,
          Type = ImageType.Primary 
        });
    }

    return result;
  }
}
