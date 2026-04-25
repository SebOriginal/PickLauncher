using System.IO;

namespace PickLauncher
{
    public class LaunchItem
    {
        public string FullPath { get; set; } = string.Empty;

        public string DisplayName => Path.GetFileName(FullPath);

        public override string ToString() => DisplayName;
    }
}