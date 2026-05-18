namespace PickLauncher.Models;

public class LaunchItem
{
    public string Path { get; set; } = "";
    public string? Group { get; set; }
    public LaunchItemType Type { get; set; }
    public bool IsBroken { get; set; }

    public string Name => System.IO.Path.GetFileName(Path);
}