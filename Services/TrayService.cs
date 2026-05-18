using System;
using System.Drawing;
using System.Windows.Forms;

namespace PickLauncher.Services
{
    public class TrayService
    {
        private readonly NotifyIcon _trayIcon;

        public TrayService(
            Icon icon,
            Action onOpen,
            Action onExit)
        {
            var trayMenu = new ContextMenuStrip();

            trayMenu.Items.Add("Open", null, (s, e) => onOpen());
            trayMenu.Items.Add("Exit", null, (s, e) => onExit());

            _trayIcon = new NotifyIcon
            {
                Icon = icon,
                Visible = true,
                ContextMenuStrip = trayMenu
            };

            _trayIcon.DoubleClick += (s, e) => onOpen();
        }

        public void Hide()
        {
            _trayIcon.Visible = false;
        }
    }
}