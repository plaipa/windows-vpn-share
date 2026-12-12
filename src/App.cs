// Share VPN for Windows - window and command line.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

[assembly: AssemblyTitle("Share VPN")]
[assembly: AssemblyProduct("Share VPN")]
[assembly: AssemblyCompany("plaipa")]
[assembly: AssemblyCopyright("Copyright © 2026 plaipa. MIT License.")]

namespace ShareVPN
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            // --stop: used by the uninstaller. Exit code 0 = sharing is off.
            if (args.Contains("--stop"))
            {
                try { Task.Run(() => Engine.Stop()).Wait(); return 0; }
                catch (AggregateException) { return 1; }
            }
            // Debug aid: --snapshot <file> writes what the app detects.
            int i = Array.IndexOf(args, "--snapshot");
            if (i >= 0 && i + 1 < args.Length) { File.WriteAllText(args[i + 1], Describe(Task.Run(() => Engine.TakeSnapshot()).Result)); return 0; }

            bool first;
            using (new Mutex(true, "ShareVPN.SingleInstance", out first))
            {
                if (!first) { FocusOther(); return 0; }
                var app = new Application();
                var ui = new MainWindow();
                // Debug aid: --render <file.png> [en|fa] [help] saves a picture of the window.
                int r = Array.IndexOf(args, "--render");
                if (r >= 0 && r + 1 < args.Length) ui.RenderAndExit(args[r + 1], args.Contains("fa"), args.Contains("help"));
                return app.Run(ui.Window);
            }
        }

        static string Describe(Snapshot s)
        {
            var b = new StringBuilder();
            b.AppendLine("admin: " + Engine.IsAdmin() + "  ics readable: " + s.IcsReadable);
            b.AppendLine("internet source: " + (s.Physical == null ? "none" : s.Physical.Name));
            b.AppendLine("detected VPN: " + (s.DetectedVpn == null ? "none" : s.DetectedVpn.Name));
            b.AppendLine("VPN adapters: " + string.Join(", ", s.Vpns.Select(v => v.Name + " [" + v.Protocol + "]")));
            b.AppendLine("LAN outputs: " + string.Join(", ", s.LanOutputs.Select(v => v.Name)));
            b.AppendLine("wifi card: " + s.HasWifi + "  hotspot on: " + s.HotspotOn + "  clients: " + s.HotspotClients);
            foreach (Adapter a in s.All)
                b.AppendLine("  " + a.Name + " | " + a.Description + " | up=" + a.Up + " hw=" + a.Hardware + " ip=" + (a.Ip ?? "-"));
            return b.ToString();
        }

        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);

        static void FocusOther()
        {
            int me = Process.GetCurrentProcess().Id;
            foreach (Process p in Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName))
                if (p.Id != me && p.MainWindowHandle != IntPtr.Zero) { ShowWindow(p.MainWindowHandle, 9); SetForegroundWindow(p.MainWindowHandle); }
        }
    }

    sealed class Choice
    {
        public string Value;
        public string Text;
        public override string ToString() { return Text; }
    }

    sealed class MainWindow
    {
        public readonly Window Window;
        readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        Snapshot snap = new Snapshot();
        bool fa, busy, refreshing, filling, hotspotLoaded;
        string route, output;
        // last message, kept so it can be translated when the language changes
        Func<string> message;
        bool messageIsError;
        int autoFailures;
        DateTime nextAuto = DateTime.MinValue;

        static readonly Brush Green = Frozen("#16A34A"), Grey = Frozen("#B8B9CC"), Amber = Frozen("#D97706"),
                              InfoBack = Frozen("#E9E9F7"), ErrorBack = Frozen("#FDECEC");

        static Brush Frozen(string color)
        {
            var b = (Brush)new BrushConverter().ConvertFromString(color);
            b.Freeze();
            return b;
        }

        T F<T>(string name) where T : class { return (T)Window.FindName(name); }
        TextBlock Txt(string name) { return F<TextBlock>(name); }
        string S(string key) { return Strings.Get(key, fa); }

        public MainWindow()
        {
            using (Stream x = Resource("MainWindow.xaml")) Window = (Window)XamlReader.Load(x);
            using (Stream png = Resource("icon.png"))
            {
                BitmapFrame icon = BitmapFrame.Create(png, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                Window.Icon = icon;
                F<Image>("Logo").Source = icon;
            }

            fa = Settings.Get("lang", CultureInfo.CurrentUICulture.TwoLetterISOLanguageName) == "fa";
            route = Settings.Get("route", ShareRequest.Auto);
            output = Settings.Get("output", null);
            F<CheckBox>("AutoBox").IsChecked = Settings.Get("autoApply", "1") == "1";
            F<ComboBox>("LangBox").SelectedIndex = fa ? 1 : 0;

            F<ComboBox>("LangBox").SelectionChanged += (o, e) =>
            {
                fa = F<ComboBox>("LangBox").SelectedIndex == 1;
                Settings.Set("lang", fa ? "fa" : "en");
                Translate();
            };
            F<ComboBox>("RouteBox").SelectionChanged += (o, e) =>
            {
                var c = F<ComboBox>("RouteBox").SelectedItem as Choice;
                if (filling || c == null) return;
                route = c.Value;
                Settings.Set("route", route);
            };
            F<ComboBox>("OutputBox").SelectionChanged += (o, e) =>
            {
                var c = F<ComboBox>("OutputBox").SelectedItem as Choice;
                if (filling || c == null) return;
                output = c.Value;
                Settings.Set("output", output);
                ShowHotspotFields();
            };
            F<CheckBox>("AutoBox").Click += (o, e) =>
            {
                Settings.Set("autoApply", F<CheckBox>("AutoBox").IsChecked == true ? "1" : "0");
                autoFailures = 0;
            };
            F<Button>("ApplyButton").Click += (o, e) => { autoFailures = 0; Apply(); };
            F<Button>("StopButton").Click += (o, e) => StopSharing();
            F<Button>("RefreshButton").Click += (o, e) => Refresh();

            Translate();
            timer.Tick += (o, e) => Refresh();
            Window.Loaded += (o, e) => { Refresh(); timer.Start(); };
        }

        static Stream Resource(string name)
        {
            return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        }

        // ------------------------------------------------------------------ texts

        void Translate()
        {
            F<Grid>("Root").FlowDirection = fa ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Window.Language = XmlLanguage.GetLanguage(fa ? "fa-IR" : "en-US");
            Window.Title = S("title");
            Txt("TitleText").Text = S("title");
            Txt("SubtitleText").Text = S("subtitle");
            F<TabItem>("TabSettings").Header = S("tab_settings");
            F<TabItem>("TabHelp").Header = S("tab_help");
            Txt("StatusHead").Text = S("status");
            Txt("SourceLabel").Text = S("source");
            Txt("VpnLabel").Text = S("vpn");
            Txt("ShareLabel").Text = S("sharing");
            Txt("FromHead").Text = S("from_box");
            Txt("ToHead").Text = S("to_box");
            Txt("SsidLabel").Text = S("ssid");
            Txt("PassLabel").Text = S("pass");
            Txt("AutoText").Text = S("auto");
            F<Button>("ApplyButton").Content = S("apply");
            F<Button>("StopButton").Content = S("stop");
            F<Button>("RefreshButton").Content = S("refresh");

            var help = F<StackPanel>("HelpPanel");
            help.Children.Clear();
            string[] h = Strings.Help(fa);
            for (int i = 0; i + 1 < h.Length; i += 2)
            {
                help.Children.Add(new TextBlock { Text = h[i], FontWeight = FontWeights.SemiBold, FontSize = 15, Margin = new Thickness(0, 0, 0, 4) });
                help.Children.Add(new TextBlock { Text = h[i + 1], TextWrapping = TextWrapping.Wrap, LineHeight = 22, Margin = new Thickness(0, 0, 0, 16) });
            }

            Version v = Assembly.GetExecutingAssembly().GetName().Version;
            InlineCollection foot = Txt("Footer").Inlines;
            foot.Clear();
            foot.Add(S("title") + " " + v.ToString(3) + "  ·  " + S("developer") + ": plaipa  ·  ");
            foot.Add(WebLink(S("download"), Strings.DownloadUrl));
            foot.Add("  ·  ");
            foot.Add(WebLink(S("github"), Strings.ProjectUrl));

            ShowSnapshot();
            ShowMessage();
        }

        static Hyperlink WebLink(string text, string url)
        {
            var link = new Hyperlink(new Run(text));
            // explorer.exe opens the default browser without passing on this app's administrator rights
            link.Click += (o, e) => Process.Start("explorer.exe", url);
            return link;
        }

        // ------------------------------------------------------------------ status

        static string Label(Adapter a)
        {
            // ⁦..⁩ keep Latin adapter names in order inside Persian text
            return "⁦" + a.Name + (a.Protocol.Length > 0 ? " (" + a.Protocol + ")" : "") + "⁩";
        }

        void Row(string name, string text, Brush color)
        {
            Txt(name + "Value").Text = text;
            Txt(name + "Value").ToolTip = text;
            F<Ellipse>(name + "Dot").Fill = color;
        }

        void ShowSnapshot()
        {
            Row("Source", snap.Physical == null ? S("source_none") : Label(snap.Physical), snap.Physical == null ? Grey : Green);

            if (snap.DetectedVpn != null) Row("Vpn", Label(snap.DetectedVpn), Green);
            else if (snap.Vpns.Count > 0) Row("Vpn", Label(snap.Vpns[0]) + " · " + S("vpn_split"), Amber);
            else Row("Vpn", S("vpn_none"), Grey);

            if (State.Source == null) Row("Share", S("sharing_off"), Grey);
            else if (!Engine.IsActive(snap)) Row("Share", S("sharing_lost"), Amber);
            else
            {
                string text = string.Format(S("sharing_on"), Label(snap.ById(State.Source)) + (fa ? " ← " : " → ") + OutputLabel(State.Output));
                if (State.Output == ShareRequest.Hotspot) text += " · " + string.Format(S("clients"), snap.HotspotClients);
                Row("Share", text, Green);
            }
            FillLists();
        }

        string OutputLabel(string id)
        {
            if (id == ShareRequest.Hotspot) return S("out_hotspot");
            Adapter a = snap.ById(id);
            return string.Format(S("out_lan"), a == null ? "?" : Label(a));
        }

        void FillLists()
        {
            filling = true;
            try
            {
                var routes = new List<Choice>();
                routes.Add(new Choice { Value = ShareRequest.Auto, Text = S("route_auto") });
                foreach (Adapter v in snap.Vpns) routes.Add(new Choice { Value = v.Id, Text = "VPN: " + Label(v) });
                // A chosen VPN that is gone stays chosen: switching to another connection silently would be unsafe.
                if (route != ShareRequest.Auto && route != ShareRequest.Direct && snap.Vpns.All(v => v.Id != route))
                {
                    Adapter gone = snap.ById(route);
                    routes.Add(new Choice { Value = route, Text = "VPN: " + (gone == null ? "" : Label(gone) + " · ") + S("route_missing") });
                }
                routes.Add(new Choice { Value = ShareRequest.Direct, Text = S("route_direct") });
                Fill(F<ComboBox>("RouteBox"), routes, route);

                var outs = new List<Choice>();
                if (snap.HasWifi) outs.Add(new Choice { Value = ShareRequest.Hotspot, Text = S("out_hotspot") });
                foreach (Adapter a in snap.LanOutputs)
                    outs.Add(new Choice { Value = a.Id, Text = string.Format(S("out_lan"), Label(a)) + (a.Up ? "" : " · " + S("out_nocable")) });
                if (outs.Count == 0) outs.Add(new Choice { Value = null, Text = S("out_none") });
                else if (output == null) output = outs[0].Value;
                Fill(F<ComboBox>("OutputBox"), outs, output);
            }
            finally { filling = false; }
            ShowHotspotFields();

            if (!hotspotLoaded && snap.Ssid.Length > 0)
            {
                hotspotLoaded = true; // later refreshes must not overwrite what the user is typing
                F<TextBox>("SsidBox").Text = snap.Ssid;
                F<TextBox>("PassBox").Text = snap.Passphrase;
            }
        }

        static void Fill(ComboBox box, List<Choice> items, string value)
        {
            if (box.IsDropDownOpen) return;
            var old = box.ItemsSource as List<Choice>;
            if (old == null || !old.Select(c => c.Text + c.Value).SequenceEqual(items.Select(c => c.Text + c.Value))) box.ItemsSource = items;
            else items = old;
            box.SelectedItem = items.FirstOrDefault(c => c.Value == value);
            if (box.SelectedItem == null && items.Count == 1 && items[0].Value == null) box.SelectedIndex = 0;
        }

        void ShowHotspotFields()
        {
            var c = F<ComboBox>("OutputBox").SelectedItem as Choice;
            F<Grid>("HotspotFields").Visibility = c != null && c.Value == ShareRequest.Hotspot ? Visibility.Visible : Visibility.Collapsed;
        }

        async void Refresh()
        {
            if (busy || refreshing) return;
            refreshing = true;
            try
            {
                Snapshot s = await Task.Run(() => Engine.TakeSnapshot());
                if (busy) return;
                snap = s;
                ShowSnapshot();
                AutoApply();
            }
            catch (Exception e) { Fail(e); }
            finally { refreshing = false; }
        }

        /// <summary>Sharing was on, got interrupted (VPN reconnect, hotspot off) and the same VPN is back: apply again.</summary>
        void AutoApply()
        {
            if (State.Source == null || Engine.IsActive(snap)) { autoFailures = 0; return; }
            if (F<CheckBox>("AutoBox").IsChecked != true || autoFailures >= 3 || DateTime.Now < nextAuto) return;
            if (Engine.ResolveRoute(snap, route) == null) return;
            nextAuto = DateTime.Now.AddSeconds(30);
            autoFailures++;
            Apply();
        }

        // ------------------------------------------------------------------ buttons

        void Busy(bool on)
        {
            busy = on;
            foreach (string b in new[] { "ApplyButton", "StopButton", "RefreshButton" }) F<Button>(b).IsEnabled = !on;
            foreach (string b in new[] { "RouteBox", "OutputBox" }) F<ComboBox>(b).IsEnabled = !on;
        }

        async void Apply()
        {
            if (busy) return;
            var chosen = F<ComboBox>("OutputBox").SelectedItem as Choice;
            if (chosen == null || chosen.Value == null) { Fail(new ShareException("err_no_output")); return; }
            var r = new ShareRequest { Route = route, Output = chosen.Value, Ssid = F<TextBox>("SsidBox").Text, Passphrase = F<TextBox>("PassBox").Text };
            await Do(() =>
            {
                Adapter from, to;
                Engine.Apply(r, out from, out to);
                return () => string.Format(S("ok_applied"), Label(from), r.Output == ShareRequest.Hotspot ? S("out_hotspot") : Label(to));
            });
        }

        async void StopSharing()
        {
            await Do(() =>
            {
                string key = Engine.Stop() ? "ok_stopped" : "ok_nothing";
                return () => S(key);
            });
        }

        async Task Do(Func<Func<string>> work)
        {
            if (busy) return;
            Busy(true);
            Say(() => S("working"), false);
            try { Say(await Task.Run(work), false); }
            catch (Exception e) { Fail(e); }
            Busy(false);
            Refresh();
        }

        void Fail(Exception e)
        {
            var agg = e as AggregateException;
            if (agg != null) e = agg.Flatten().InnerException ?? e;
            var known = e as ShareException;
            if (known != null) Say(() => S(known.Key) + (known.Detail.Length > 0 ? "\n⁦" + known.Detail + "⁩" : ""), true);
            else Say(() => S("err_unknown") + "\n⁦" + e.Message + "⁩", true);
        }

        void Say(Func<string> text, bool error) { message = text; messageIsError = error; ShowMessage(); }

        void ShowMessage()
        {
            var card = F<Border>("MessageCard");
            card.Visibility = message == null ? Visibility.Collapsed : Visibility.Visible;
            card.Background = messageIsError ? ErrorBack : InfoBack;
            Txt("MessageText").Text = message == null ? "" : message();
        }

        // ------------------------------------------------------------------ debug aid

        public void RenderAndExit(string path, bool persian, bool help)
        {
            Window.Loaded += async (o, e) =>
            {
                F<ComboBox>("LangBox").SelectedIndex = persian ? 1 : 0;
                fa = persian;
                F<TextBox>("SsidBox").Text = "My-Hotspot"; F<TextBox>("PassBox").Text = "example-pass"; hotspotLoaded = true; // keep the real ones out of pictures
                Translate();
                if (help) F<TabControl>("Tabs").SelectedIndex = 1;
                await Task.Delay(4000);
                var root = (FrameworkElement)Window.Content;
                int w = (int)Window.ActualWidth, hgt = (int)Window.ActualHeight;
                var visual = new DrawingVisual();
                using (DrawingContext d = visual.RenderOpen())
                {
                    d.DrawRectangle(Window.Background, null, new Rect(0, 0, w, hgt));
                    var brush = new VisualBrush(root) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top };
                    d.DrawRectangle(brush, null, new Rect(20, 16, root.ActualWidth, root.ActualHeight));
                }
                var bmp = new RenderTargetBitmap(w, hgt, 96, 96, PixelFormats.Pbgra32);
                bmp.Render(visual);
                var png = new PngBitmapEncoder();
                png.Frames.Add(BitmapFrame.Create(bmp));
                using (FileStream f = File.Create(path)) png.Save(f);
                Window.Close();
            };
        }
    }
}
