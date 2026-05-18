using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using PickLauncher.Forms;
using System.Linq;

namespace PickLauncher.Services
{
    public class LauncherService
    {
        private readonly SettingsService _settings;
        private readonly List<LaunchItem> _items;

        public LauncherService(SettingsService settings, List<LaunchItem> items)
        {
            _settings = settings;
            _items = items;
        }

        public bool AddItem(LaunchItem item)
        {
            bool exists = _items.Any(x =>
                x.Path.Equals(item.Path, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            _items.Add(item);
            _settings.Save(_items);

            return true;
        }
        public void RemoveItem(LaunchItem item)
        {
            _items.Remove(item);
            _settings.Save(_items);
        }

        public bool LaunchItem(LaunchItem item)
        {
            // item missing
            if (!File.Exists(item.Path) && !Directory.Exists(item.Path))
            {
                return false;
            }

            Process.Start(new ProcessStartInfo(item.Path)
            {
                UseShellExecute = true
            });

            return true;
        }

        public void RefreshAllFolders()
        {
            var folders = _items
                .Where(x => !string.IsNullOrWhiteSpace(x.Group))
                .Select(x => x.Group!)
                .Distinct()
                .ToList();

            foreach (var folder in folders)
            {
                if (!Directory.Exists(folder))
                    continue;

                // remove old
                _items.RemoveAll(x => x.Group == folder);

                // reload folders
                foreach (var d in Directory.GetDirectories(folder).OrderBy(x => x))
                {
                    _items.Add(new LaunchItem
                    {
                        Path = d,
                        Type = LaunchItemType.Folder,
                        Group = folder
                    });
                }

                // reload files
                foreach (var f in Directory.GetFiles(folder).OrderBy(x => x))
                {
                    _items.Add(new LaunchItem
                    {
                        Path = f,
                        Type = LaunchItemType.File,
                        Group = folder
                    });
                }
            }

            _settings.Save(_items);
        }

        public void SyncFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                return;

            if (!Directory.Exists(folder))
                return;

            // alte Position merken
            int insertIndex = _items.FindIndex(x => x.Group == folder);

            if (insertIndex == -1)
                insertIndex = _items.Count;

            // alte Items entfernen
            _items.RemoveAll(x => x.Group == folder);

            // neue Items vorbereiten
            var newItems = new List<LaunchItem>();

            foreach (var d in Directory.GetDirectories(folder).OrderBy(x => x))
            {
                newItems.Add(new LaunchItem
                {
                    Path = d,
                    Type = LaunchItemType.Folder,
                    Group = folder
                });
            }

            foreach (var f in Directory.GetFiles(folder).OrderBy(x => x))
            {
                newItems.Add(new LaunchItem
                {
                    Path = f,
                    Type = LaunchItemType.File,
                    Group = folder
                });
            }

            // an alter Position einfügen
            _items.InsertRange(insertIndex, newItems);

            _settings.Save(_items);
        }

        public bool RevealItem(LaunchItem item)
        {
            if (!File.Exists(item.Path) && !Directory.Exists(item.Path))
                return false;

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = File.Exists(item.Path)
                    ? $"/select,\"{item.Path}\""
                    : item.Path,
                UseShellExecute = true
            });

            return true;
        }
    }
}