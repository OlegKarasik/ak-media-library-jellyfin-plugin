using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;

public abstract class DirectoryImageProviderBase<TItemType> : ILocalImageProvider
{
  public string Name => "AK-Media-Library";

  public bool Supports(
    BaseItem item)
  {
    return item is TItemType;
  }

  public IEnumerable<LocalImageInfo> GetImages(
    BaseItem item, 
    IDirectoryService directoryService)
  {
    var result = new List<LocalImageInfo>();

    if (string.IsNullOrEmpty(item.Path))
    {
      return result;
    }

    var files = directoryService.GetFileSystemEntries(item.Path);
    var image = files.FirstOrDefault(i => MediaConstants.DirectoryImages.Contains(i.Name));
    if (image is not null)
    {
      result.Add(
        new LocalImageInfo
        {
          FileInfo = image,
          Type = ImageType.Primary 
        });
    }

    var imageBackground = files.FirstOrDefault(i => MediaConstants.DirectoryImagesBackground.Contains(i.Name));
    if (imageBackground is not null)
    {
      result.Add(
        new LocalImageInfo
        {
          FileInfo = imageBackground,
          Type = ImageType.Backdrop 
        });
    }

    return result;
  }
}

