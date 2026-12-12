// Share VPN for Windows - installer and uninstaller in one exe. ShareVPN.exe is embedded in it.
//   Share-VPN-Setup.exe        window
//   Share-VPN-Setup.exe /S     silent install
//   Uninstall.exe [/S]         remove (a copy of the installer, placed in the install folder)
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

[assembly: AssemblyTitle("Share VPN Setup")]
[assembly: AssemblyProduct("Share VPN")]
[assembly: AssemblyCompany("plaipa")]
[assembly: AssemblyCopyright("Copyright © 2026 plaipa. MIT License.")]

namespace ShareVPN
{
    static class Setup
    {
        const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\ShareVPN";
        static bool fa;

#if TESTBUILD
        // Lets build.ps1 -Test try the installer without administrator rights and without touching the real system.
        static readonly RegistryKey Hive = Registry.CurrentUser;
        static readonly string Base = Environment.GetEnvironmentVariable("SHAREVPN_TEST_DIR");
        static readonly string Dir = Path.Combine(Base, "Program Files", "Share VPN");
        static readonly string StartMenu = Path.Combine(Base, "Start Menu");
        static readonly string Desktop = Path.Combine(Base, "Desktop");
#else
        static readonly RegistryKey Hive = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Share VPN");
        static readonly string StartMenu = Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms);
        static readonly string Desktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
#endif
        static readonly string AppExe = Path.Combine(Dir, "ShareVPN.exe");
        static readonly string UninstallExe = Path.Combine(Dir, "Uninstall.exe");
        static readonly string StartLink = Path.Combine(StartMenu, "Share VPN.lnk");
        static readonly string DesktopLink = Path.Combine(Desktop, "Share VPN.lnk");

        static string S(string key) { return Strings.Get(key, fa); }

        [STAThread]
        static int Main(string[] args)
        {
            fa = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "fa";
            bool silent = args.Any(a => a.Equals("/S", StringComparison.OrdinalIgnoreCase));
            string me = Assembly.GetExecutingAssembly().Location;
            bool uninstall = Path.GetFileName(me).Equals("Uninstall.exe", StringComparison.OrdinalIgnoreCase);
            try
            {
                if (uninstall) return Uninstall(silent);
                if (silent) { Install(false); return 0; }
            }
            catch (Exception e)
            {
                if (!silent) Box(S("setup_failed") + "\n" + e.Message, MessageBoxButton.OK, MessageBoxImage.Error);
                return 1;
            }
            return new Application().Run(BuildWindow());
        }

        static MessageBoxResult Box(string text, MessageBoxButton buttons, MessageBoxImage image)
        {
            return MessageBox.Show(text, S("setup_title"), buttons, image, MessageBoxResult.None,
                fa ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : MessageBoxOptions.None);
        }

        // ------------------------------------------------------------------ install / remove

        static bool AppIsOpen()
        {
            return Process.GetProcessesByName("ShareVPN").Length > 0;
        }

        static void Install(bool desktopLink)
        {
            if (AppIsOpen()) throw new InvalidOperationException(S("setup_running"));
            Directory.CreateDirectory(Dir);
            using (Stream from = Resource("ShareVPN.exe"))
            using (FileStream to = File.Create(AppExe)) from.CopyTo(to);
            File.Copy(Assembly.GetExecutingAssembly().Location, UninstallExe, true);

            Directory.CreateDirectory(StartMenu);
            Shortcut(StartLink);
            if (desktopLink) { Directory.CreateDirectory(Desktop); Shortcut(DesktopLink); }

            using (RegistryKey k = Hive.CreateSubKey(UninstallKey))
            {
                k.SetValue("DisplayName", "Share VPN");
                k.SetValue("DisplayVersion", Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
                k.SetValue("Publisher", "plaipa");
                k.SetValue("DisplayIcon", AppExe);
                k.SetValue("InstallLocation", Dir);
                k.SetValue("URLInfoAbout", Strings.ProjectUrl);
                k.SetValue("UninstallString", "\"" + UninstallExe + "\"");
                k.SetValue("QuietUninstallString", "\"" + UninstallExe + "\" /S");
                k.SetValue("EstimatedSize", (int)((new FileInfo(AppExe).Length + new FileInfo(UninstallExe).Length) / 1024), RegistryValueKind.DWord);
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }

        static void Shortcut(string path)
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(t);
            object link = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { path });
            Type lt = link.GetType();
            lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] { AppExe });
            lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, link, new object[] { Dir });
            lt.InvokeMember("Description", BindingFlags.SetProperty, null, link, new object[] { "Share VPN" });
            lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
        }

        static int Uninstall(bool silent)
        {
            if (!silent && Box(S("setup_remove_ask"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return 2;
            if (AppIsOpen()) throw new InvalidOperationException(S("setup_running"));
            if (File.Exists(AppExe))
            {
                using (Process p = Process.Start(new ProcessStartInfo(AppExe, "--stop") { UseShellExecute = false }))
                {
                    p.WaitForExit();
                    if (p.ExitCode != 0) throw new InvalidOperationException(S("setup_stop_failed"));
                }
            }
            // Only the files the installer created are deleted.
            foreach (string file in new[] { StartLink, DesktopLink, AppExe }) if (File.Exists(file)) File.Delete(file);
            Hive.DeleteSubKeyTree(UninstallKey, false);
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\ShareVPN", false);
            if (!silent) Box(S("setup_removed"), MessageBoxButton.OK, MessageBoxImage.Information);

            // A running exe can't delete itself: a hidden command does it a moment later. rmdir only removes an empty folder.
            string cmd = "/d /c ping -n 3 127.0.0.1 >nul & del /q \"" + UninstallExe + "\" & rmdir \"" + Dir + "\"";
            Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"), cmd)
            {
                CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Environment.SystemDirectory
            });
            return 0;
        }

        // ------------------------------------------------------------------ window

        static Stream Resource(string name)
        {
            return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        }

        static Window BuildWindow()
        {
            BitmapFrame icon;
            using (Stream png = Resource("icon.png")) icon = BitmapFrame.Create(png, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);

            var lang = new ComboBox { Width = 104, HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(8, 5, 8, 5) };
            lang.Items.Add("English");
            lang.Items.Add("فارسی");
            lang.SelectedIndex = fa ? 1 : 0;

            var logo = new Image { Source = icon, Width = 110, Height = 110, FlowDirection = FlowDirection.LeftToRight };
            var title = new TextBlock { Text = "Share VPN", FontSize = 24, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center };
            var intro = new TextBlock { TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 6, 0, 18) };
            var folder = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.DimGray, Margin = new Thickness(0, 0, 0, 10) };
            var desktop = new CheckBox { IsChecked = true, VerticalContentAlignment = VerticalAlignment.Center };
            var status = new TextBlock { TextWrapping = TextWrapping.Wrap, MinHeight = 40, Margin = new Thickness(0, 12, 0, 8) };
            var main = new Button
            {
                Padding = new Thickness(28, 9, 28, 9), FontWeight = FontWeights.SemiBold, IsDefault = true, Foreground = Brushes.White,
                Background = (Brush)new BrushConverter().ConvertFromString("#4F39D6"), BorderThickness = new Thickness(0)
            };
            var close = new Button { Padding = new Thickness(20, 9, 20, 9), Margin = new Thickness(10, 0, 0, 0), IsCancel = true, Background = Brushes.White };

            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(main);
            buttons.Children.Add(close);
            var panel = new StackPanel { Margin = new Thickness(26, 18, 26, 22) };
            foreach (UIElement e in new UIElement[] { lang, logo, title, intro, folder, desktop, status, buttons }) panel.Children.Add(e);

            var w = new Window
            {
                Content = panel, Width = 460, SizeToContent = SizeToContent.Height, ResizeMode = ResizeMode.CanMinimize, Icon = icon,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, FontFamily = new FontFamily("Segoe UI"), FontSize = 14,
                Background = (Brush)new BrushConverter().ConvertFromString("#F5F6FB")
            };
            bool done = false;
            Action translate = () =>
            {
                panel.FlowDirection = fa ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
                w.Title = S("setup_title");
                intro.Text = S("setup_intro");
                folder.Text = S("setup_folder") + ": ⁦" + Dir + "⁩";
                desktop.Content = S("setup_desktop");
                main.Content = S(done ? "setup_open" : "setup_install");
                close.Content = S("setup_close");
                status.Text = done ? S("setup_done") : "";
            };
            lang.SelectionChanged += (o, e) => { fa = lang.SelectedIndex == 1; translate(); };
            close.Click += (o, e) => w.Close();
            main.Click += (o, e) =>
            {
                if (done) { Process.Start(AppExe); w.Close(); return; }
                try
                {
                    Install(desktop.IsChecked == true);
                    done = true;
                    desktop.IsEnabled = false;
                    translate();
                }
                catch (Exception x) { status.Text = S("setup_failed") + " " + x.Message; }
            };
            translate();
            return w;
        }
    }
}
