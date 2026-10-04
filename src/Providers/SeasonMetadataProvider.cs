using System.Globalization;
using System.Text.Json;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Providers;

public class SeasonMetadataProvider : DirectoryMetadataProviderBase<Season, SeasonMetadataJson>, ILocalMetadataProvider<Season> 
{
  public string Name => "AK-Media-Library";

  public async Task<MetadataResult<Season>> GetMetadata(
    ItemInfo info, 
    IDirectoryService directoryService, 
    CancellationToken cancellationToken)
  {
    var result = new MetadataResult<Season>();
    if (string.IsNullOrEmpty(info.Path))
    {
      // Without the path it is impossible for us to get the metadata
      //
      return result;
    }

    result.Item        = new Season();
    result.HasMetadata = true;

    // Here we fill the default set of metadata properties
    //
    this.SetDefaultProperties(result, info, directoryService);

    var metadataJson = await this.GetMetadataJsonAsync(info, directoryService);
    if (metadataJson is null)
    {
      // If there are no metadata file, then we just return the default metadata
      //
      return result;
    }

    // Here we fill the properties from metadata json
    //
    this.SetJsonProperties(result, metadataJson);

    return result;
  }

  private void SetJsonProperties(
    MetadataResult<Season> result,
    SeasonMetadataJson metadataJson)
  {
    ArgumentNullException.ThrowIfNull(result);
    ArgumentNullException.ThrowIfNull(metadataJson);

    if (metadataJson.Summary is not null)
    {
      var s = $"{Environment.NewLine}-{Environment.NewLine}";
      result.Item.Overview = string.Join(s, metadataJson.Summary.Select(i => i.Trim()));
    }
  }
}
