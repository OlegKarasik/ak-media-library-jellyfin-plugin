public static class MediaConstants
{
  private static string[] imageExtensions = [
    ".jpg", ".png"
  ];

  public static string[] DirectoryImages { get; }

  public static string[] DirectoryImagesBackground { get; }

  static MediaConstants()
  {
    DirectoryImages           = [.. imageExtensions.Select(i => $"this.image{i}")];
    DirectoryImagesBackground = [.. imageExtensions.Select(i => $"this.image-background{i}")];
  }
}
