using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

class Launcher
{
    static string BaseDir = AppDomain.CurrentDomain.BaseDirectory;
    static string AppDir = Path.Combine(BaseDir, "App");
    static string CoreExe = Path.Combine(AppDir, "Bloatynosy.exe");

    static bool RuntimeInstalled()
    {
        string fx = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "dotnet", "shared", "Microsoft.WindowsDesktop.App");
        if (!Directory.Exists(fx)) return false;
        foreach (string d in Directory.GetDirectories(fx))
            if (Path.GetFileName(d).StartsWith("11.")) return true;
        return false;
    }

    static void StartApp()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = CoreExe,
            WorkingDirectory = AppDir,
            UseShellExecute = true
        });
    }

    [STAThread]
    static void Main()
    {
        // Runtime already there: just launch the real app, no fuss.
        if (RuntimeInstalled()) { StartApp(); return; }

        // Find the bundled runtime installer in Dependencies.
        string depDir = Path.Combine(BaseDir, "Dependencies");
        string installer = null;
        if (Directory.Exists(depDir))
        {
            string[] hits = Directory.GetFiles(depDir, "windowsdesktop-runtime-11*.exe");
            if (hits.Length > 0) installer = hits[0];
        }
        if (installer == null)
        {
            MessageBox.Show(
                "Bloatynosy needs the .NET 11 Desktop Runtime, and the installer was not found in the Dependencies folder.",
                "Bloatynosy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Modal window while the installer runs silently in the background.
        Application.EnableVisualStyles();
        var form = new Form
        {
            Text = "Bloatynosy",
            Width = 430,
            Height = 155,
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ControlBox = false,
            TopMost = true
        };
        var label = new Label
        {
            Text = "Installing dependencies, please wait...",
            Width = 390,
            Height = 30,
            Location = new Point(12, 15),
            TextAlign = ContentAlignment.MiddleCenter
        };
        var bar = new ProgressBar
        {
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Width = 390,
            Height = 20,
            Location = new Point(12, 58)
        };
        form.Controls.Add(label);
        form.Controls.Add(bar);

        form.Shown += (s, e) =>
        {
            var t = new Thread(() =>
            {
                int code = -1;
                try
                {
                    var p = Process.Start(new ProcessStartInfo
                    {
                        FileName = installer,
                        Arguments = "/install /quiet /norestart",
                        UseShellExecute = true
                    });
                    p.WaitForExit();
                    code = p.ExitCode;
                }
                catch (Exception) { code = -2; }

                form.BeginInvoke((Action)(() =>
                {
                    form.Close();
                    if (code == 0 || code == 3010 || RuntimeInstalled())
                        StartApp();
                    else
                        MessageBox.Show(
                            "The dependency install did not finish (code " + code + "). Bloatynosy cannot start yet.",
                            "Bloatynosy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));
            });
            t.IsBackground = true;
            t.Start();
        };

        Application.Run(form);
    }
}
