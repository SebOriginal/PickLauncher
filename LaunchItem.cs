using System.IO;
using System.Text.Json.Serialization;

namespace PickLauncher
{
    public enum LaunchItemType
    {
        File,
        Folder
    }

    public class LaunchItem
    {
        public string Path { get; set; } = "";

        public LaunchItemType Type { get; set; }

        // 🔥 NEU: Gruppierung (Ordnerzuordnung)
        public string? Group { get; set; }
        public bool IsBroken { get; set; } = false;

        [JsonIgnore]
        public string Name => System.IO.Path.GetFileName(Path);
    }
}