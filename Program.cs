using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace PickLauncher.Forms;

static class Program
{
    private static Mutex? mutex;

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_RESTORE = 9;

    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        bool createdNew;

        mutex = new Mutex(
            true,
            "PickLauncher_SingleInstance",
            out createdNew);

        // App läuft bereits
        if (!createdNew)
        {
            var current = Process.GetCurrentProcess();

            foreach (var process in Process.GetProcessesByName(current.ProcessName))
            {
                if (process.Id != current.Id)
                {
                    IntPtr handle = process.MainWindowHandle;

                    if (handle != IntPtr.Zero)
                    {
                        ShowWindow(handle, SW_RESTORE);
                        SetForegroundWindow(handle);
                    }

                    break;
                }
            }

            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}