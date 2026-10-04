using System.Text.Json;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Providers;

public abstract class JsonMetadataProviderBase<TItemType, TItemMetadataJsonType>
  where TItemType : BaseItem
  where TItemMetadataJsonType : class
{
  protected async Task<TItemMetadataJsonType?> GetMetadataJsonAsync(
    IDirectoryService directoryService,
    string name)
  {
    ArgumentNullException.ThrowIfNull(directoryService);
    ArgumentException.ThrowIfNullOrEmpty(name);

    var entry = directoryService.GetFile(name);
    if (entry is null)
    {
      return null;
    }

    await using var fs = new FileStream(entry.FullName, FileMode.Open, FileAccess.Read);
    return await JsonSerializer.DeserializeAsync<TItemMetadataJsonType>(fs);
  }
}
