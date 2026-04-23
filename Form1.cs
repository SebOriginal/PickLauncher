using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PickLauncher
{
    public partial class Form1 : Form
    {
        private string folderPath = "";

        public Form1()
        {
            InitializeComponent();

            this.Text = "PickLauncher";
            this.Width = 400;
            this.Height = 150;

            Button btnPickFolder = new Button();
            btnPickFolder.Text = "Select Folder";
            btnPickFolder.Top = 10;
            btnPickFolder.Left = 10;
            btnPickFolder.Click += BtnPickFolder_Click;
            this.Controls.Add(btnPickFolder);

            ComboBox combo = new ComboBox();
            combo.Name = "comboFiles";
            combo.Top = 50;
            combo.Left = 10;
            combo.Width = 250;
            this.Controls.Add(combo);

            Button btnLaunch = new Button();
            btnLaunch.Text = "Open";
            btnLaunch.Top = 50;
            btnLaunch.Left = 270;
            btnLaunch.Click += BtnLaunch_Click;
            this.Controls.Add(btnLaunch);
        }

        private void BtnPickFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    folderPath = dialog.SelectedPath;

                    var combo = this.Controls.Find("comboFiles", true).FirstOrDefault() as ComboBox;
                    combo.Items.Clear();

                    var files = Directory.GetFiles(folderPath);

                    foreach (var file in files)
                    {
                        combo.Items.Add(file);
                    }

                    if (combo.Items.Count > 0)
                        combo.SelectedIndex = 0;
                }
            }
        }

        private void BtnLaunch_Click(object sender, EventArgs e)
        {
            var combo = this.Controls.Find("comboFiles", true).FirstOrDefault() as ComboBox;

            if (combo.SelectedItem == null) return;

            string file = combo.SelectedItem.ToString();

            Process.Start(new ProcessStartInfo(file)
            {
                UseShellExecute = true
            });
        }
    }
}