using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PickLauncher.Services
{
    public class IconService
    {
        private readonly ImageList _imageList;
        private readonly Dictionary<string, int> _cache = new();

        public IconService(ImageList imageList)
        {
            _imageList = imageList;
            _imageList.ImageSize = new Size(16, 16);
        }

        public int GetIconIndex(LaunchItem item)
        {
            if (item == null)
                return -1;

            string key = item.Type == LaunchItemType.Folder
                ? "folder"
                : item.Path.ToLower();

            if (_cache.TryGetValue(key, out int idx))
                return idx;

            Icon icon = GetShellIcon(item.Path);

            _imageList.Images.Add(icon);

            int index = _imageList.Images.Count - 1;
            _cache[key] = index;

            return index;
        }

        private Icon GetShellIcon(string path)
        {
            try
            {
                if (Directory.Exists(path))
                    return SystemIcons.WinLogo;

                if (!File.Exists(path))
                    return SystemIcons.Application;

                // wichtigste Änderung:
                return Icon.ExtractAssociatedIcon(path) ?? SystemIcons.Application;
            }
            catch
            {
                return SystemIcons.Application;
            }
        }
    }
}