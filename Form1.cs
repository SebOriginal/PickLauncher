using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Text.Json;

namespace PickLauncher
{
    public partial class Form1 : Form
    {
        // Last selected folder path
        private string folderPath = "";

        // All stored launch items
        private List<LaunchItem> allItems = new List<LaunchItem>();

        // UI controls
        private ListView list = new ListView();
        private TextBox txtSearch = new TextBox();
        private Label lblCount = new Label();

        // Icon handling and cache
        private ImageList imageList = new ImageList();
        private Dictionary<string, int> iconCache = new Dictionary<string, int>();

        // System tray
        private NotifyIcon? trayIcon;
        private ContextMenuStrip? trayMenu;

        // Application icon
        private Icon appIcon = new Icon("assets/app.ico");

        // App constants
        private const string APP_VERSION = "v0.2.1";
        private const int HOTKEY_ID = 9000;

        // Settings path
        private readonly string settingsDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PickLauncher");

        private string SettingsFile => Path.Combine(settingsDir, "settings.json");

        // Win32 hotkey functions
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const uint MOD_CONTROL = 0x0002;
        private const uint VK_SPACE = 0x20;

        // Tracks if app is exiting
        private bool isExiting = false;

        public Form1()
        {
            InitializeComponent();

            // Basic window setup
            this.Text = "PickLauncher";
            this.Width = 520;
            this.Height = 450;
            this.Icon = appIcon;

            this.FormClosing += Form1_FormClosing;

            // Register global hotkey (Ctrl + Space)
            RegisterHotKey(this.Handle, HOTKEY_ID, MOD_CONTROL, VK_SPACE);

            // Configure icon list
            imageList.ImageSize = new Size(16, 16);
            list.SmallImageList = imageList;

            // Build UI and features
            BuildMenu();
            BuildUI();
            BuildTray();

            // Load saved data
            LoadSettings();
        }

        // ---------------- UI ----------------

        // Builds main UI layout and controls
        private void BuildUI()
        {
            txtSearch.SetBounds(10, 30, 480, 25);
            txtSearch.PlaceholderText = "Search...";
            txtSearch.TextChanged += TxtSearch_TextChanged;
            Controls.Add(txtSearch);

            lblCount.SetBounds(10, 55, 480, 20);
            Controls.Add(lblCount);

            list.SetBounds(10, 75, 480, 300);
            list.View = View.Details;

            list.ShowGroups = true;
            list.FullRowSelect = true;
            list.HeaderStyle = ColumnHeaderStyle.None;
            list.Columns.Add("Name", 420);

            list.DoubleClick += (s, e) => LaunchSelected();
            list.KeyDown += List_KeyDown;

            BuildContextMenu();

            Controls.Add(list);

            Shown += (s, e) => txtSearch.Focus();
        }

        // ---------------- MENU ----------------

        // Creates the top menu bar
        private void BuildMenu()
        {
            MenuStrip menu = new MenuStrip();

            var file = new ToolStripMenuItem("File");
            file.DropDownItems.Add("Open Folder...", null, (s, e) => PickFolder());
            file.DropDownItems.Add("Open File...", null, (s, e) => PickFile());
            file.DropDownItems.Add("Resync Folders", null, (s, e) => RefreshAllFolders());
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add("Exit", null, (s, e) => ExitApp());

            var settings = new ToolStripMenuItem("Settings");
            settings.DropDownItems.Add("Open settings.json", null, (s, e) => ShowSettings());

            var help = new ToolStripMenuItem("Help");
            help.DropDownItems.Add("About", null, (s, e) => ShowAbout());

            menu.Items.Add(file);
            menu.Items.Add(settings);
            menu.Items.Add(help);

            this.MainMenuStrip = menu;
            Controls.Add(menu);
        }

        // ---------------- DATA ----------------

        // Loads items from settings.json
        private void LoadSettings()
        {
            try
            {
                if (!File.Exists(SettingsFile))
                    return;

                string json = File.ReadAllText(SettingsFile);

                if (string.IsNullOrWhiteSpace(json))
                    return;

                var loaded = JsonSerializer.Deserialize<List<LaunchItem>>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (loaded == null)
                    return;

                allItems.Clear();

                foreach (var item in loaded)
                {
                    // 🔥 VALIDATION: skip broken entries
                    if (string.IsNullOrWhiteSpace(item.Path))
                        continue;

                    if (!File.Exists(item.Path) && !Directory.Exists(item.Path))
                    {
                        item.IsBroken = true;
                    }

                    allItems.Add(item);
                }

                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error:\n" + ex.Message);

                // 🔥 IMPORTANT: don't leave UI in half state
                allItems.Clear();
                RefreshList();
            }
        }

        // Saves items to settings.json
        private void SaveSettings()
        {
            try
            {
                if (!Directory.Exists(settingsDir))
                    Directory.CreateDirectory(settingsDir);

                File.WriteAllText(SettingsFile,
                    JsonSerializer.Serialize(allItems,
                        new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error:\n" + ex.Message);
            }
        }

        // ---------------- CORE ACTIONS ----------------

        // Adds a new item
        private void AddItem(LaunchItem item)
        {
            allItems.Add(item);
            SaveSettings();
            RefreshList();
        }

        // Removes selected items
        private void RemoveSelected()
        {
            var selected = list.SelectedItems.Cast<ListViewItem>().ToList();

            foreach (var li in selected)
                if (li.Tag is LaunchItem item)
                    allItems.Remove(item);

            SaveSettings();
            RefreshList();
        }

        // Launches selected item
        private void LaunchSelected()
        {
            if (list.SelectedItems.Count == 0)
                return;

            if (list.SelectedItems[0].Tag is not LaunchItem item)
                return;

            // 🔥 check if file/folder still exists
            if (!File.Exists(item.Path) && !Directory.Exists(item.Path))
            {
                var result = MessageBox.Show(
                    "This file or folder no longer exists.\n\nRemove it from launcher?",
                    "Item not found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    allItems.Remove(item);
                    SaveSettings();
                    RefreshList();
                }

                return;
            }

            Process.Start(new ProcessStartInfo(item.Path)
            {
                UseShellExecute = true
            });
        }

        // ---------------- FILE LOADING ----------------

        // Adds all files and folders from selected directory
        private void PickFolder()
        {
            using var dlg = new FolderBrowserDialog();

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            folderPath = dlg.SelectedPath;

            foreach (var f in Directory.GetDirectories(folderPath))
                AddItem(new LaunchItem { Path = f, Type = LaunchItemType.Folder, Group = folderPath });

            foreach (var f in Directory.GetFiles(folderPath))
                AddItem(new LaunchItem { Path = f, Type = LaunchItemType.File, Group = folderPath });
        }

        // Adds selected files
        private void PickFile()
        {
            using var dlg = new OpenFileDialog();
            dlg.Multiselect = true;

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            foreach (var f in dlg.FileNames)
                AddItem(new LaunchItem { Path = f, Type = LaunchItemType.File });
        }

        private void RefreshAllFolders()
        {
            var folders = allItems
                .Where(x => !string.IsNullOrWhiteSpace(x.Group))
                .Select(x => x.Group!)
                .Distinct()
                .ToList();

            foreach (var folder in folders)
            {
                if (!Directory.Exists(folder))
                    continue;

                // remove old
                allItems.RemoveAll(x => x.Group == folder);

                // reload
                foreach (var d in Directory.GetDirectories(folder).OrderBy(x => x))
                    allItems.Add(new LaunchItem { Path = d, Type = LaunchItemType.Folder, Group = folder });

                foreach (var f in Directory.GetFiles(folder).OrderBy(x => x))
                    allItems.Add(new LaunchItem { Path = f, Type = LaunchItemType.File, Group = folder });
            }

            SaveSettings();
            RefreshList();
        }

        // ---------------- RENDER ----------------

        // Refreshes list with grouping and search filter
        private void RefreshList()
        {
            list.BeginUpdate();

            list.Items.Clear();
            list.Groups.Clear();

            string search = txtSearch.Text?.ToLower() ?? "";

            // 🔥 1. erst filtern
            var filtered = allItems
                .Where(i =>
                    string.IsNullOrWhiteSpace(search) ||
                    i.Name.ToLower().Contains(search))
                .ToList();

            // 🔥 2. stabile Gruppenreihenfolge basierend auf erster Erscheinung
            var groupOrder = filtered
                .Select(i => string.IsNullOrWhiteSpace(i.Group)
                    ? "Loose Files"
                    : Path.GetFileName(i.Group))
                .Distinct()
                .ToList();

            foreach (var groupName in groupOrder)
            {
                var listGroup = new ListViewGroup(groupName);
                list.Groups.Add(listGroup);

                var groupItems = filtered
                    .Where(i =>
                        (string.IsNullOrWhiteSpace(i.Group)
                            ? "Loose Files"
                            : Path.GetFileName(i.Group)) == groupName)
                    .OrderBy(i => i.Name) // stabile Sortierung innerhalb der Gruppe
                    .ToList();

                foreach (var item in groupItems)
                {
                    var displayName = item.Name;

                    if (item.IsBroken)
                    {
                        displayName = "⚠ " + displayName;
                    }

                    var li = new ListViewItem(displayName)
                    {
                        Group = listGroup,
                        Tag = item,
                        ImageIndex = GetIconIndex(item)
                    };

                    if (item.IsBroken)
                    {
                        li.ForeColor = Color.Gray;
                    }

                    list.Items.Add(li);
                }
            }

            list.EndUpdate();
            UpdateCount();
        }

        // Triggered on search input change
        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            RefreshList();
        }

        // ---------------- ICONS ----------------

        // Gets or caches icon index
        private int GetIconIndex(LaunchItem item)
        {
            string key = item.Type == LaunchItemType.Folder
                ? "folder"
                : Path.GetExtension(item.Path).ToLower();

            if (iconCache.TryGetValue(key, out int idx))
                return idx;

            Icon icon;

            try
            {
                if (item.Type == LaunchItemType.Folder || !File.Exists(item.Path))
                {
                    icon = SystemIcons.Application;
                }
                else
                {
                    icon = Icon.ExtractAssociatedIcon(item.Path) ?? SystemIcons.Application;
                }
            }
            catch
            {
                icon = SystemIcons.Application;
            }

            imageList.Images.Add(icon);

            int index = imageList.Images.Count - 1;
            iconCache[key] = index;

            return index;
        }

        // ---------------- INPUT ----------------

        // Handles keyboard input in list
        private void List_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                foreach (ListViewItem item in list.Items)
                    item.Selected = true;

                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Delete)
                RemoveSelected();

            if (e.KeyCode == Keys.Enter)
                LaunchSelected();
        }

        // ---------------- UI HELPERS ----------------

        // Updates item count label
        private void UpdateCount()
        {
            lblCount.Text = $"{list.Items.Count} items";
        }

        // Builds right-click menu
        private void BuildContextMenu()
        {
            var cms = new ContextMenuStrip();

            cms.Items.Add("Open", null, (s, e) => LaunchSelected());
            cms.Items.Add("Reveal in Explorer", null, (s, e) => RevealSelected());
            cms.Items.Add("Resync Folder", null, (s, e) => SyncSelectedFolder());
            cms.Items.Add(new ToolStripSeparator());
            cms.Items.Add("Remove", null, (s, e) => RemoveSelected());

            list.ContextMenuStrip = cms;
        }

        private void SyncSelectedFolder()
        {
            if (list.SelectedItems.Count == 0)
                return;

            if (list.SelectedItems[0].Tag is not LaunchItem item)
                return;

            if (string.IsNullOrWhiteSpace(item.Group))
                return;

            string folder = item.Group;

            if (!Directory.Exists(folder))
                return;

            // 🔥 1. alte Position der Gruppe merken
            int insertIndex = allItems.FindIndex(x => x.Group == folder);

            if (insertIndex == -1)
                insertIndex = allItems.Count;

            // 🔥 2. alte Items entfernen
            allItems.RemoveAll(x => x.Group == folder);

            // 🔥 3. neue Items vorbereiten (sortiert)
            var newItems = new List<LaunchItem>();

            foreach (var d in Directory.GetDirectories(folder).OrderBy(x => x))
                newItems.Add(new LaunchItem { Path = d, Type = LaunchItemType.Folder, Group = folder });

            foreach (var f in Directory.GetFiles(folder).OrderBy(x => x))
                newItems.Add(new LaunchItem { Path = f, Type = LaunchItemType.File, Group = folder });

            // 🔥 4. an alter Position wieder einfügen
            allItems.InsertRange(insertIndex, newItems);

            SaveSettings();
            RefreshList();
        }
        // Opens file in Explorer
        private void RevealSelected()
        {
            if (list.SelectedItems.Count == 0)
                return;

            if (list.SelectedItems[0].Tag is not LaunchItem item)
                return;

            // 🔥 check if file/folder still exists
            if (!File.Exists(item.Path) && !Directory.Exists(item.Path))
            {
                var result = MessageBox.Show(
                    "This item no longer exists.\n\nRemove it from launcher?",
                    "Not found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    allItems.Remove(item);
                    SaveSettings();
                    RefreshList();
                }

                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = File.Exists(item.Path)
                    ? $"/select,\"{item.Path}\""
                    : item.Path,
                UseShellExecute = true
            });
        }

        // ---------------- TRAY ----------------

        // Initializes system tray icon
        private void BuildTray()
        {
            trayMenu = new ContextMenuStrip();

            trayMenu.Items.Add("Open", null, (s, e) => ShowWindow());
            trayMenu.Items.Add("Exit", null, (s, e) => ExitApp());

            trayIcon = new NotifyIcon
            {
                Icon = appIcon,
                Visible = true,
                ContextMenuStrip = trayMenu
            };
        }

        // Shows main window
        private void ShowWindow()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        // Exits application
        private void ExitApp()
        {
            isExiting = true;

            if (trayIcon != null)
                trayIcon.Visible = false;

            UnregisterHotKey(this.Handle, HOTKEY_ID);

            Application.Exit();
        }

        // ---------------- HOTKEY ----------------

        // Handles global hotkey messages
        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                if (Visible)
                    Hide();
                else
                    ShowWindow();
            }

            base.WndProc(ref m);
        }

        // ---------------- WINDOW CLOSE ----------------

        // Minimizes to tray instead of closing
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (isExiting)
                return;

            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        // ---------------- HELP ----------------

        // Shows version info
        private void ShowAbout()
        {
            MessageBox.Show($"PickLauncher {APP_VERSION}");
        }

        // Opens settings file
        private void ShowSettings()
        {
            if (File.Exists(SettingsFile))
                Process.Start(new ProcessStartInfo(SettingsFile) { UseShellExecute = true });
        }
    }
}