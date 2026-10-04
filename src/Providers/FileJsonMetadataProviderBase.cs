using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Providers;

public abstract class FileJsonMetadataProviderBase<TItemType, TItemMetadataJsonType> : JsonMetadataProviderBase<TItemType, TItemMetadataJsonType>
  where TItemType : BaseItem
  where TItemMetadataJsonType : class
{
  protected void SetDefaultProperties(
    MetadataResult<TItemType> result,
    ItemInfo info,
    IDirectoryService directoryService)
  {
    ArgumentNullException.ThrowIfNull(result);
    ArgumentNullException.ThrowIfNull(info);
    ArgumentNullException.ThrowIfNull(directoryService);

    var entry = directoryService.GetFileSystemEntry(info.Path);
    if (entry is not null)
    {
      var name = Path.GetFileNameWithoutExtension(entry.Name);

      result.Item.Name     = name;
      result.Item.SortName = name;
    }
  }

  protected async Task<TItemMetadataJsonType?> GetMetadataJsonAsync(
    ItemInfo info,
    IDirectoryService directoryService)
  {
    ArgumentNullException.ThrowIfNull(info);
    ArgumentNullException.ThrowIfNull(directoryService);

    return await this.GetMetadataJsonAsync(directoryService, $"{info.Path}.props.json");
  }
}

