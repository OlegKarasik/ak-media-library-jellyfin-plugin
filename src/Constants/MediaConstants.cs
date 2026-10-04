public static class MediaConstants
{
  private static string[] imageExtensions = [
    ".jpg", ".png"
  ];

  public static string[] SeasonImages { get; }

  static MediaConstants()
  {
    SeasonImages = [.. imageExtensions.Select(i => $"this.image{i}")];
  }
}
