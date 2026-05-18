using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Text.Json;
using PickLauncher.Services;

namespace PickLauncher.Forms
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
        private TrayService _trayService;

        // Application icon
        private Icon appIcon = LoadAppIcon();

        // App constants
        private const string APP_VERSION = "v0.3.0";
        private const int HOTKEY_ID = 9000;
        private readonly SettingsService _settings;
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

        private LauncherService _launcherService;
        private IconService _iconService;
        private ListService _listService;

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

            _iconService = new IconService(imageList);

            // Build UI and features
            BuildMenu();
            BuildUI();
            _trayService = new TrayService(
            appIcon,
            ShowWindow,
            ExitApp);

            _settings = new SettingsService(SettingsFile);

            // ZUERST laden
            allItems = _settings.Load();

            // DANACH Service erstellen
            _launcherService = new LauncherService(_settings, allItems);
            _listService = new ListService();

            RefreshList();
        }

        // ---------------- UI ----------------

        private static Icon LoadAppIcon()
        {
            var assembly = typeof(Form1).Assembly;

            using var stream = assembly.GetManifestResourceStream(
                "PickLauncher.assets.app.ico");

            if (stream == null)
                return SystemIcons.Application;

            return new Icon(stream);
        }
        
        // Builds main UI layout and controls
        private void BuildUI()
        {
            txtSearch.SetBounds(10, 30, 480, 25);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.PlaceholderText = "Search...";
            txtSearch.TextChanged += TxtSearch_TextChanged;
            Controls.Add(txtSearch);

            lblCount.SetBounds(10, 55, 480, 20);
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblCount);

            list.SetBounds(10, 75, 480, 300);
            list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            list.View = View.Details;

            list.ShowGroups = true;
            list.FullRowSelect = true;
            list.HeaderStyle = ColumnHeaderStyle.None;
            list.Columns.Add("Name", 420);

            list.DoubleClick += (s, e) => LaunchSelected();
            list.KeyDown += List_KeyDown;

            list.AllowDrop = true;
            list.DragEnter += List_DragEnter;
            list.DragDrop += List_DragDrop;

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

        // // ---------------- CORE ACTIONS ----------------

        // Adds a new item
        private bool AddItem(LaunchItem item)
        {
            return _launcherService.AddItem(item);
        }

        // Removes selected items
        private void RemoveSelected()
        {
            var selected = list.SelectedItems.Cast<ListViewItem>().ToList();

            foreach (var li in selected)
            {
                if (li.Tag is LaunchItem item)
                {
                    _launcherService.RemoveItem(item);
                }
            }

            RefreshList();
        }

        // Launches selected item
        private void LaunchSelected()
        {
            if (list.SelectedItems.Count == 0)
                return;

            if (list.SelectedItems[0].Tag is not LaunchItem item)
                return;

            bool success = _launcherService.LaunchItem(item);

            if (success)
                return;

            var result = MessageBox.Show(
                "This file or folder no longer exists.\n\nRemove it from launcher?",
                "Item not found",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _launcherService.RemoveItem(item);
                RefreshList();
            }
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
            {
                AddItem(new LaunchItem
                {
                    Path = f,
                    Type = LaunchItemType.Folder,
                    Group = folderPath
                });
            }

            foreach (var f in Directory.GetFiles(folderPath))
            {
                AddItem(new LaunchItem
                {
                    Path = f,
                    Type = LaunchItemType.File,
                    Group = folderPath
                });
            }

            RefreshList();
        }

        // Adds selected files
        private void PickFile()
        {
            using var dlg = new OpenFileDialog();
            dlg.Multiselect = true;

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            foreach (var f in dlg.FileNames)
            {
                AddItem(new LaunchItem
                {
                    Path = f,
                    Type = LaunchItemType.File
                });
            }

            RefreshList();
        }

        private void RefreshAllFolders()
        {
            _launcherService.RefreshAllFolders();
            RefreshList();
        }

        // ---------------- RENDER ----------------

        private void RefreshList()
        {
            list.BeginUpdate();

            list.Items.Clear();
            list.Groups.Clear();

            var view = _listService.BuildView(txtSearch.Text, allItems);
            ApplyView(view);

            list.EndUpdate();
            UpdateCount();
        }

        // Triggered on search input change
        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            RefreshList();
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

        private void List_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void List_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] paths)
                return;

            foreach (var path in paths)
            {
                // Ordner
                if (Directory.Exists(path))
                {
                    foreach (var d in Directory.GetDirectories(path))
                    {
                        AddItem(new LaunchItem
                        {
                            Path = d,
                            Type = LaunchItemType.Folder,
                            Group = path
                        });
                    }

                    foreach (var f in Directory.GetFiles(path))
                    {
                        AddItem(new LaunchItem
                        {
                            Path = f,
                            Type = LaunchItemType.File,
                            Group = path
                        });
                    }
                }

                // Datei
                else if (File.Exists(path))
                {
                    AddItem(new LaunchItem
                    {
                        Path = path,
                        Type = LaunchItemType.File
                    });
                }
            }

            RefreshList();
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

            _launcherService.SyncFolder(item.Group);

            RefreshList();
        }
        // Opens file in Explorer
        private void RevealSelected()
        {
            if (list.SelectedItems.Count == 0)
                return;

            if (list.SelectedItems[0].Tag is not LaunchItem item)
                return;

            bool success = _launcherService.RevealItem(item);

            if (success)
                return;

            var result = MessageBox.Show(
                "This item no longer exists.\n\nRemove it from launcher?",
                "Not found",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _launcherService.RemoveItem(item);
                RefreshList();
            }
        }

        private void ApplyView(List<ListGroupVm> view)
        {
            list.Groups.Clear();
            list.Items.Clear();

            foreach (var group in view)
            {
                var listGroup = new ListViewGroup(group.GroupName);
                list.Groups.Add(listGroup);

                foreach (var item in group.Items)
                {
                    var displayName = item.Name;

                    if (item.IsBroken)
                        displayName = "⚠ " + displayName;

                    var li = new ListViewItem(displayName)
                    {
                        Group = listGroup,
                        Tag = item,
                        ImageIndex = _iconService.GetIconIndex(item)
                    };

                    if (item.IsBroken)
                        li.ForeColor = Color.Gray;

                    list.Items.Add(li);
                }
            }
        }

        // Shows main window
        private void ShowWindow()
        {
            Show();
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;

            BringToFront();
            Activate();

            TopMost = true;
            TopMost = false;
        }

        // Exits application
        private void ExitApp()
        {
            isExiting = true;

            _trayService.Hide();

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