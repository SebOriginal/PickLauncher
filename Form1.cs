using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace PickLauncher
{
    public partial class Form1 : Form
    {
        private string folderPath = "";
        private List<string> allFiles = new List<string>();

        private ListView list = new ListView();
        private TextBox txtSearch = new TextBox();

        private NotifyIcon? trayIcon;
        private ContextMenuStrip? trayMenu;

        private Icon appIcon = new Icon("assets/app.ico");

        private const string APP_VERSION = "v0.1.0";

        private const int HOTKEY_ID = 9000;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const uint MOD_CONTROL = 0x0002;
        private const uint VK_SPACE = 0x20;

        public Form1()
        {
            InitializeComponent();

            this.Text = "PickLauncher";
            this.Width = 520;
            this.Height = 420;

            this.Icon = appIcon;

            this.FormClosing += Form1_FormClosing;

            RegisterHotKey(this.Handle, HOTKEY_ID, MOD_CONTROL, VK_SPACE);

            BuildMenu();
            BuildUI();
            BuildTray();
        }

        // ---------------- MENU ----------------

        private void BuildMenu()
        {
            MenuStrip menu = new MenuStrip();

            // FILE
            ToolStripMenuItem file = new ToolStripMenuItem("File");

            ToolStripMenuItem openFolder = new ToolStripMenuItem("Open Folder...");
            openFolder.Click += (s, e) => PickFolder();

            ToolStripMenuItem exit = new ToolStripMenuItem("Exit");
            exit.Click += (s, e) => ExitApp();

            file.DropDownItems.Add(openFolder);
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(exit);

            // HELP
            ToolStripMenuItem help = new ToolStripMenuItem("Help");

            ToolStripMenuItem about = new ToolStripMenuItem("About");
            about.Click += (s, e) => ShowAbout();

            ToolStripMenuItem update = new ToolStripMenuItem("Check for Updates");
            update.Click += (s, e) =>
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/SebOriginal/PickLauncher",
                    UseShellExecute = true
                });
            };

            help.DropDownItems.Add(about);
            help.DropDownItems.Add(update);

            menu.Items.Add(file);
            menu.Items.Add(help);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }

        // ---------------- UI ----------------

        private void BuildUI()
        {
            txtSearch.Top = 30;
            txtSearch.Left = 10;
            txtSearch.Width = 480;
            txtSearch.PlaceholderText = "Search...";
            txtSearch.TextChanged += TxtSearch_TextChanged;
            this.Controls.Add(txtSearch);

            list.Top = 70;
            list.Left = 10;
            list.Width = 480;
            list.Height = 300;

            list.View = View.Details;
            list.FullRowSelect = true;
            list.HeaderStyle = ColumnHeaderStyle.None;
            list.Columns.Add("Name", 420);

            list.SmallImageList = new ImageList();
            list.SmallImageList.ImageSize = new Size(16, 16);

            list.DoubleClick += (s, e) => LaunchSelected();
            list.KeyDown += List_KeyDown;

            this.Controls.Add(list);

            this.Shown += (s, e) => txtSearch.Focus();
        }

        // ---------------- TRAY ----------------

        private void BuildTray()
        {
            trayMenu = new ContextMenuStrip();

            trayMenu.Items.Add("Open", null, (s, e) => ShowWindow());
            trayMenu.Items.Add($"About ({APP_VERSION})", null, (s, e) => ShowAbout());
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("Exit", null, (s, e) => ExitApp());

            trayIcon = new NotifyIcon();
            trayIcon.Text = "PickLauncher";
            trayIcon.Icon = appIcon;
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;

            trayIcon.DoubleClick += (s, e) => ShowWindow();
        }

        // ---------------- CORE ----------------

        private void PickFolder()
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                folderPath = dialog.SelectedPath;
                this.Text = "PickLauncher - " + folderPath;

                allFiles = Directory.GetFiles(folderPath).ToList();

                txtSearch.Text = "";
                LoadList(allFiles);
            }
        }

        private void LoadList(List<string> files)
        {
            list.Items.Clear();
            list.SmallImageList?.Images.Clear();

            int i = 0;

            foreach (var file in files)
            {
                Icon? icon = Icon.ExtractAssociatedIcon(file);

                list.SmallImageList?.Images.Add(icon ?? SystemIcons.Application);

                list.Items.Add(new ListViewItem(Path.GetFileName(file))
                {
                    ImageIndex = i,
                    Tag = file
                });

                i++;
            }

            if (list.Items.Count > 0)
                list.Items[0].Selected = true;
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var q = txtSearch.Text.ToLower();

            var filtered = allFiles
                .Where(f => Path.GetFileName(f).ToLower().Contains(q))
                .ToList();

            LoadList(filtered);
        }

        private void List_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LaunchSelected();
                e.Handled = true;
            }
        }

        private void LaunchSelected()
        {
            if (list.SelectedItems.Count == 0) return;

            var file = list.SelectedItems[0].Tag as string;

            if (!string.IsNullOrEmpty(file))
            {
                Process.Start(new ProcessStartInfo(file)
                {
                    UseShellExecute = true
                });
            }
        }

        // ---------------- WINDOW ----------------

        private void ShowWindow()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void ExitApp()
        {
            if (trayIcon != null)
                trayIcon.Visible = false;

            UnregisterHotKey(this.Handle, HOTKEY_ID);
            Application.Exit();
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                $"PickLauncher\nVersion {APP_VERSION}\n\nMinimal Windows Launcher",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ---------------- HOTKEY ----------------

        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                if (this.Visible)
                    this.Hide();
                else
                    ShowWindow();
            }

            base.WndProc(ref m);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }
    }
}