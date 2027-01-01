// Share VPN for Windows - network engine.
// Finds the VPN adapter, and shares it with a LAN adapter or the Windows Mobile Hotspot
// using two built-in Windows features: Internet Connection Sharing (ICS) and Mobile Hotspot.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using Windows.Networking.Connectivity;
using Windows.Networking.NetworkOperators;

namespace ShareVPN
{
    /// <summary>An error the UI can translate: Key is a key of Strings, Detail is extra technical text.</summary>
    public sealed class ShareException : Exception
    {
        public readonly string Key;
        public readonly string Detail;
        public ShareException(string key, string detail = "") : base(key + " " + detail) { Key = key; Detail = detail; }
    }

    public sealed class Adapter
    {
        public string Id;            // "{GUID}", upper case
        public string Name;
        public string Description;
        public string Ip;            // first IPv4 address, or null
        public int Index = -1;       // IPv4 interface index
        public bool Up;
        public bool HasGateway;
        public bool Hardware;
        public bool IsWifi;
        public bool IsEthernet;
        public bool IsHotspot;       // the virtual adapter the Windows hotspot runs on
        public bool IsVpn;
        public string Protocol = ""; // IKEv2, L2TP, WireGuard... when it can be recognised
    }

    public sealed class Snapshot
    {
        public List<Adapter> All = new List<Adapter>();
        public List<Adapter> Vpns = new List<Adapter>();
        public Adapter DetectedVpn;  // the VPN that carries the default route
        public Adapter Physical;     // the real internet connection (Wi-Fi, Ethernet, USB...)
        public List<Adapter> LanOutputs = new List<Adapter>();
        public bool HasWifi;

        public bool HotspotOn;
        public uint HotspotClients;
        public string Ssid = "";
        public string Passphrase = "";

        public bool IcsReadable;     // false without administrator rights
        public string IcsPublicId;   // what Windows is really sharing right now
        public string IcsPrivateId;
        public bool IcsRunning;      // the sharing service is up; the two ids above stay set even when it is not

        public Adapter ById(string id)
        {
            return id == null ? null : All.FirstOrDefault(a => a.Id == id);
        }

        public Adapter HotspotAdapter
        {
            get { return All.FirstOrDefault(a => a.IsHotspot && a.Up && a.Ip != null); }
        }
    }

    public sealed class ShareRequest
    {
        public const string Auto = "auto";
        public const string Direct = "direct";
        public const string Hotspot = "hotspot";

        public string Route = Auto;      // auto | direct | adapter id
        public string Output = Hotspot;  // hotspot | adapter id
        public string Ssid;
        public string Passphrase;
    }

    public static class Engine
    {
        // Virtual adapters that are never a VPN.
        static readonly Regex NotVpn = new Regex(
            "hyper-v|vmware|virtualbox|wi-fi direct|bluetooth|loopback|wan miniport|npcap|teredo|isatap|6to4|kernel debug|hosted network|vethernet|wsl",
            RegexOptions.IgnoreCase);

        static readonly KeyValuePair<string, string>[] KnownProtocols =
        {
            new KeyValuePair<string, string>("wireguard", "WireGuard"),
            new KeyValuePair<string, string>("nordlynx", "WireGuard"),
            new KeyValuePair<string, string>("openvpn", "OpenVPN"),
            new KeyValuePair<string, string>("tap-", "OpenVPN / TAP"),
            new KeyValuePair<string, string>("wintun", "TUN"),
            new KeyValuePair<string, string>("tun", "TUN"),
        };

        // ------------------------------------------------------------------ snapshot

        public static Snapshot TakeSnapshot()
        {
            var s = new Snapshot();
            HashSet<string> hardware = HardwareAdapterIds();
            Dictionary<string, RasLink> ras = RasConnections();
            int best = BestInterfaceIndex();

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                Adapter a = Describe(ni, hardware, ras);
                s.All.Add(a);
                if (a.IsVpn) s.Vpns.Add(a);
                if (a.Hardware && a.IsWifi) s.HasWifi = true;
            }

            Adapter route = best < 0 ? null : s.All.FirstOrDefault(a => a.Index == best);
            if (route != null && route.IsVpn) s.DetectedVpn = route;

            if (route != null && !route.IsVpn) s.Physical = route;
            else s.Physical = s.All.FirstOrDefault(a => a.Up && a.Hardware && a.HasGateway && a.Ip != null);

            s.LanOutputs = s.All.Where(a => a.Hardware && a.IsEthernet && a != s.Physical).ToList();

            ReadHotspot(s);
            ReadIcs(s);
            return s;
        }

        static Adapter Describe(NetworkInterface ni, HashSet<string> hardware, Dictionary<string, RasLink> ras)
        {
            var a = new Adapter
            {
                Id = NormalizeId(ni.Id),
                Name = ni.Name,
                Description = ni.Description ?? "",
                Up = ni.OperationalStatus == OperationalStatus.Up,
                IsWifi = ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211,
                IsEthernet = ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet
                          || ni.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet
                          || ni.NetworkInterfaceType == NetworkInterfaceType.FastEthernetT
                          || ni.NetworkInterfaceType == NetworkInterfaceType.FastEthernetFx,
            };
            a.Hardware = hardware.Contains(a.Id);
            a.IsHotspot = a.Description.IndexOf("Wi-Fi Direct Virtual Adapter", StringComparison.OrdinalIgnoreCase) >= 0;

            try
            {
                IPInterfaceProperties p = ni.GetIPProperties();
                UnicastIPAddressInformation ip = p.UnicastAddresses
                    .FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork
                                      && !u.Address.ToString().StartsWith("169.254."));
                if (ip != null) a.Ip = ip.Address.ToString();
                a.HasGateway = p.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork
                                                        && !g.Address.Equals(IPAddress.Any));
                IPv4InterfaceProperties v4 = p.GetIPv4Properties();
                if (v4 != null) a.Index = v4.Index;
            }
            catch (NetworkInformationException) { } // the adapter has no IPv4, or just went away

            RasLink link;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Ppp)
            {
                // Windows' own VPN connections (IKEv2, L2TP, SSTP, PPTP) are PPP adapters, but so is PPPoE broadband.
                bool known = ras.TryGetValue(a.Name, out link);
                a.IsVpn = a.Up && a.Ip != null && (!known || link.DeviceType.Equals("vpn", StringComparison.OrdinalIgnoreCase));
                if (known) a.Protocol = link.Protocol;
            }
            else
            {
                string text = a.Name + " " + a.Description;
                a.IsVpn = a.Up && a.Ip != null && !a.Hardware && !NotVpn.IsMatch(text);
                if (a.IsVpn)
                {
                    foreach (KeyValuePair<string, string> k in KnownProtocols)
                        if (text.IndexOf(k.Key, StringComparison.OrdinalIgnoreCase) >= 0) { a.Protocol = k.Value; break; }
                }
            }
            return a;
        }

        static string NormalizeId(string id)
        {
            Guid g;
            return Guid.TryParse(id, out g) ? g.ToString("B").ToUpperInvariant() : (id ?? "").ToUpperInvariant();
        }

        static HashSet<string> HardwareAdapterIds()
        {
            var ids = new HashSet<string>();
            using (var q = new ManagementObjectSearcher(@"root\StandardCimv2",
                       "SELECT InterfaceGuid FROM MSFT_NetAdapter WHERE HardwareInterface = TRUE"))
            using (ManagementObjectCollection rows = q.Get())
                foreach (ManagementBaseObject row in rows)
                    using (row) ids.Add(NormalizeId(row["InterfaceGuid"] as string));
            return ids;
        }

        [DllImport("iphlpapi.dll")]
        static extern int GetBestInterface(uint destAddr, out int bestIfIndex);

        static int BestInterfaceIndex()
        {
            int index;
            uint dest = BitConverter.ToUInt32(new byte[] { 8, 8, 8, 8 }, 0); // only a route lookup, nothing is sent
            return GetBestInterface(dest, out index) == 0 ? index : -1;
        }

        // ------------------------------------------------------------------ Windows' own VPN connections (RAS)

        sealed class RasLink { public string DeviceType; public string Protocol; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
        struct RASCONN
        {
            public int dwSize;
            public IntPtr hrasconn;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 257)] public string szEntryName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)] public string szDeviceType;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)] public string szDeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szPhonebook;
            public int dwSubEntry;
            public Guid guidEntry;
            public int dwFlags;
            public long luid;
            public Guid guidCorrelationId;
        }

        [DllImport("rasapi32.dll", CharSet = CharSet.Unicode)]
        static extern int RasEnumConnections([In, Out] RASCONN[] conns, ref int size, out int count);

        static Dictionary<string, RasLink> RasConnections()
        {
            var found = new Dictionary<string, RasLink>(StringComparer.OrdinalIgnoreCase);
            int one = Marshal.SizeOf(typeof(RASCONN));
            var conns = new RASCONN[16];
            conns[0].dwSize = one;
            int size = one * conns.Length, count;
            if (RasEnumConnections(conns, ref size, out count) != 0) return found;
            for (int i = 0; i < count; i++)
            {
                Match m = Regex.Match(conns[i].szDeviceName ?? "", @"\((.+)\)"); // "WAN Miniport (IKEv2)"
                found[conns[i].szEntryName] = new RasLink
                {
                    DeviceType = conns[i].szDeviceType ?? "",
                    Protocol = m.Success ? m.Groups[1].Value : ""
                };
            }
            return found;
        }

        // ------------------------------------------------------------------ Mobile Hotspot

        /// <summary>The hotspot manager, always created on the physical connection: Windows often refuses VPN profiles.</summary>
        static NetworkOperatorTetheringManager HotspotManager(Adapter physical)
        {
            ConnectionProfile profile = null;
            if (physical != null)
            {
                foreach (ConnectionProfile p in NetworkInformation.GetConnectionProfiles())
                {
                    if (p.NetworkAdapter == null || NormalizeId(p.NetworkAdapter.NetworkAdapterId.ToString()) != physical.Id) continue;
                    if (p.GetNetworkConnectivityLevel() == NetworkConnectivityLevel.None) continue;
                    profile = p;
                    break;
                }
            }
            if (profile == null) profile = NetworkInformation.GetInternetConnectionProfile();
            if (profile == null) return null;
            TetheringCapability cap = NetworkOperatorTetheringManager.GetTetheringCapabilityFromConnectionProfile(profile);
            if (cap != TetheringCapability.Enabled) throw new ShareException("err_hotspot_capability", cap.ToString());
            return NetworkOperatorTetheringManager.CreateFromConnectionProfile(profile);
        }

        static void ReadHotspot(Snapshot s)
        {
            if (!s.HasWifi) return;
            try
            {
                NetworkOperatorTetheringManager tm = HotspotManager(s.Physical);
                if (tm == null) return;
                s.HotspotOn = tm.TetheringOperationalState == TetheringOperationalState.On;
                s.HotspotClients = tm.ClientCount;
                NetworkOperatorTetheringAccessPointConfiguration c = tm.GetCurrentAccessPointConfiguration();
                s.Ssid = c.Ssid;
                s.Passphrase = c.Passphrase;
            }
            catch (ShareException) { }   // hotspot not available: Apply reports the reason
            catch (COMException) { }
            catch (UnauthorizedAccessException) { }
        }

        static void CheckHotspotRequest(Snapshot s, ShareRequest r)
        {
            if (!s.HasWifi) throw new ShareException("err_no_wifi");
            if (s.Physical == null) throw new ShareException("err_no_internet");
            string ssid = (r.Ssid ?? "").Trim();
            string pass = r.Passphrase ?? "";
            if (ssid.Length == 0 || Encoding.UTF8.GetByteCount(ssid) > 32) throw new ShareException("err_ssid");
            if (pass.Length < 8 || pass.Length > 63 || pass.Any(ch => ch < 32 || ch > 126)) throw new ShareException("err_pass");
        }

        static void StartHotspot(Snapshot s, ShareRequest r)
        {
            string ssid = r.Ssid.Trim(), pass = r.Passphrase;
            NetworkOperatorTetheringManager tm = HotspotManager(s.Physical);
            if (tm == null) throw new ShareException("err_no_internet");
            // Start from a clean hotspot so an older routing is not left behind.
            if (tm.TetheringOperationalState != TetheringOperationalState.Off) StopHotspot(tm);

            NetworkOperatorTetheringAccessPointConfiguration c = tm.GetCurrentAccessPointConfiguration();
            if (c.Ssid != ssid || c.Passphrase != pass)
            {
                c.Ssid = ssid;
                c.Passphrase = pass;
                Windows.Foundation.IAsyncAction set = tm.ConfigureAccessPointAsync(c);
                Wait(set, 20000, "err_hotspot_start");
                set.GetResults();
            }
            var start = tm.StartTetheringAsync();
            Wait(start, 40000, "err_hotspot_start");
            NetworkOperatorTetheringOperationResult done = start.GetResults();
            if (done.Status != TetheringOperationStatus.Success)
                throw new ShareException("err_hotspot_start", done.Status + " " + done.AdditionalErrorMessage);
        }

        static void StopHotspot(NetworkOperatorTetheringManager tm)
        {
            if (tm == null || tm.TetheringOperationalState == TetheringOperationalState.Off) return;
            var stop = tm.StopTetheringAsync();
            Wait(stop, 30000, "err_hotspot_stop");
            NetworkOperatorTetheringOperationResult done = stop.GetResults();
            if (done.Status != TetheringOperationStatus.Success)
                throw new ShareException("err_hotspot_stop", done.Status + " " + done.AdditionalErrorMessage);
        }

        /// <summary>Waits for a Windows Runtime operation. Polling keeps the build free of the Windows SDK, which AsTask() needs.</summary>
        static void Wait(Windows.Foundation.IAsyncInfo op, int milliseconds, string errorKey)
        {
            DateTime end = DateTime.UtcNow.AddMilliseconds(milliseconds);
            while (op.Status == Windows.Foundation.AsyncStatus.Started)
            {
                if (DateTime.UtcNow > end) { op.Cancel(); throw new ShareException(errorKey, "timeout"); }
                Thread.Sleep(100);
            }
            if (op.Status == Windows.Foundation.AsyncStatus.Error) throw new ShareException(errorKey, op.ErrorCode.Message);
            if (op.Status == Windows.Foundation.AsyncStatus.Canceled) throw new ShareException(errorKey, "canceled");
        }

        static Adapter WaitForHotspotAdapter()
        {
            HashSet<string> hardware = HardwareAdapterIds();
            var none = new Dictionary<string, RasLink>();
            for (int i = 0; i < 30; i++)
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    Adapter a = Describe(ni, hardware, none);
                    if (a.IsHotspot && a.Ip != null) return a;
                }
                Thread.Sleep(500);
            }
            throw new ShareException("err_hotspot_adapter");
        }

        // ------------------------------------------------------------------ Internet Connection Sharing (ICS)

        const int IcsPublic = 0, IcsPrivate = 1;

        sealed class IcsConnection
        {
            public string Id;
            public string Name;
            public object Config;   // INetSharingConfiguration
            public bool Shared { get { return (bool)Get(Config, "SharingEnabled"); } }
            public int Role { get { return Convert.ToInt32(Get(Config, "SharingConnectionType")); } }
            public void Enable(int role) { Call(Config, "EnableSharing", role); }
            public void Disable() { Call(Config, "DisableSharing"); }
        }

        static object Get(object com, string name, params object[] args)
        {
            return Invoke(com, name, BindingFlags.GetProperty, args);
        }

        static object Call(object com, string name, params object[] args)
        {
            return Invoke(com, name, BindingFlags.InvokeMethod, args);
        }

        static object Invoke(object com, string name, BindingFlags kind, object[] args)
        {
            try { return com.GetType().InvokeMember(name, kind, null, com, args); }
            catch (TargetInvocationException e) { throw e.InnerException ?? e; }
        }

        static List<IcsConnection> IcsConnections()
        {
            Type t = Type.GetTypeFromProgID("HNetCfg.HNetShare");
            if (t == null) throw new ShareException("err_ics_missing");
            object manager = Activator.CreateInstance(t);
            if (!(bool)Get(manager, "SharingInstalled")) throw new ShareException("err_ics_missing");
            var list = new List<IcsConnection>();
            foreach (object conn in (IEnumerable)Get(manager, "EnumEveryConnection"))
            {
                object props = Get(manager, "NetConnectionProps", conn);
                list.Add(new IcsConnection
                {
                    Id = NormalizeId(Get(props, "Guid") as string),
                    Name = Get(props, "Name") as string,
                    Config = Get(manager, "INetSharingConfigurationForINetConnection", conn)
                });
            }
            return list;
        }

        static void ReadIcs(Snapshot s)
        {
            s.IcsRunning = SharingServiceRunning();
            if (!IsAdmin()) return;
            try
            {
                foreach (IcsConnection c in IcsConnections())
                {
                    if (!c.Shared) continue;
                    Adapter a = Match(s, c);
                    string id = a != null ? a.Id : c.Id;
                    if (c.Role == IcsPublic) s.IcsPublicId = id; else s.IcsPrivateId = id;
                }
                s.IcsReadable = true;
            }
            catch (ShareException) { }
            catch (COMException) { }
        }

        static Adapter Match(Snapshot s, IcsConnection c)
        {
            return s.ById(c.Id) ?? s.All.FirstOrDefault(a => a.Name == c.Name);
        }

        static IcsConnection Find(List<IcsConnection> list, Adapter a)
        {
            IcsConnection c = list.FirstOrDefault(x => x.Id == a.Id) ?? list.FirstOrDefault(x => x.Name == a.Name);
            if (c == null) throw new ShareException("err_ics_adapter", a.Name);
            return c;
        }

        static void ShareWithIcs(Adapter from, Adapter to)
        {
            EnsureSharingService(false);
            try { TryShare(from, to); }
            catch (COMException)
            {
                // ICS is known to fail on stale settings from an earlier network; a service restart clears that.
                EnsureSharingService(true);
                try { TryShare(from, to); }
                catch (COMException e) { throw new ShareException("err_ics_enable", "0x" + e.ErrorCode.ToString("X8") + " " + e.Message.Trim()); }
            }
        }

        static void TryShare(Adapter from, Adapter to)
        {
            List<IcsConnection> list = IcsConnections();
            foreach (IcsConnection c in list) if (c.Shared) c.Disable(); // Windows allows one shared connection at a time
            ForgetRemovedAdapters();
            Find(list, from).Enable(IcsPublic);
            Find(list, to).Enable(IcsPrivate);

            List<IcsConnection> check = IcsConnections();
            IcsConnection a = Find(check, from), b = Find(check, to);
            if (!a.Shared || a.Role != IcsPublic || !b.Shared || b.Role != IcsPrivate) throw new ShareException("err_ics_verify");
        }

        /// <summary>
        /// Many VPN apps create a new adapter on every connect. Windows keeps the old one marked as shared, where
        /// EnumEveryConnection no longer lists it, and then refuses to share anything else (0x80040201).
        /// Call it after every listed connection is turned off: whatever is still marked belongs to a removed adapter.
        /// </summary>
        static void ForgetRemovedAdapters()
        {
            try
            {
                using (var q = new ManagementObjectSearcher(@"root\Microsoft\HomeNet",
                           "SELECT * FROM HNet_ConnectionProperties WHERE IsIcsPublic = TRUE OR IsIcsPrivate = TRUE"))
                using (ManagementObjectCollection rows = q.Get())
                    foreach (ManagementObject row in rows)
                        using (row)
                        {
                            row["IsIcsPublic"] = false;
                            row["IsIcsPrivate"] = false;
                            row.Put();
                        }
            }
            catch (ManagementException) { }  // sharing may still work; if not, EnableSharing reports the error
            catch (COMException) { }
            catch (UnauthorizedAccessException) { }
        }

        static bool SharingServiceRunning()
        {
            try { using (var svc = new ServiceController("SharedAccess")) return svc.Status == ServiceControllerStatus.Running; }
            catch (InvalidOperationException) { return false; }
        }

        static void EnsureSharingService(bool restart)
        {
            try
            {
                using (var svc = new ServiceController("SharedAccess"))
                {
                    if (restart && svc.Status == ServiceControllerStatus.Running && svc.CanStop)
                    {
                        svc.Stop();
                        svc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(20));
                        svc.Refresh();
                    }
                    if (svc.Status == ServiceControllerStatus.Stopped)
                    {
                        svc.Start();
                        svc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(20));
                    }
                }
            }
            catch (InvalidOperationException e) { throw new ShareException("err_ics_service", Inner(e)); }
            catch (System.ServiceProcess.TimeoutException e) { throw new ShareException("err_ics_service", e.Message); }
        }

        static string Inner(Exception e) { return e.InnerException != null ? e.InnerException.Message : e.Message; }

        // ------------------------------------------------------------------ what the buttons do

        public static bool IsAdmin()
        {
            using (var id = System.Security.Principal.WindowsIdentity.GetCurrent())
                return new System.Security.Principal.WindowsPrincipal(id)
                    .IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        }

        public static Adapter ResolveRoute(Snapshot s, string route)
        {
            if (route == ShareRequest.Auto) return s.DetectedVpn;
            if (route == ShareRequest.Direct) return s.Physical;
            return s.Vpns.FirstOrDefault(v => v.Id == route);
        }

        /// <summary>
        /// Shares the chosen connection. If a VPN was asked for and none is connected, nothing is changed:
        /// devices are never moved to the direct connection by accident.
        /// </summary>
        public static void Apply(ShareRequest r, out Adapter from, out Adapter to)
        {
            if (!IsAdmin()) throw new ShareException("err_admin");
            Snapshot s = TakeSnapshot();
            bool direct = r.Route == ShareRequest.Direct;
            from = ResolveRoute(s, r.Route);
            if (from == null) throw new ShareException(direct ? "err_no_internet" : "err_no_vpn");

            if (r.Output == ShareRequest.Hotspot)
            {
                CheckHotspotRequest(s, r);
                // An old ICS pair would keep the hotspot from starting cleanly.
                foreach (IcsConnection c in IcsConnections()) if (c.Shared) c.Disable();
                State.Save(from.Id, ShareRequest.Hotspot);
                try
                {
                    StartHotspot(s, r);
                    to = WaitForHotspotAdapter();
                    if (!direct)
                    {
                        ShareWithIcs(from, to);
                        NetworkOperatorTetheringManager tm = HotspotManager(s.Physical);
                        if (tm == null || tm.TetheringOperationalState != TetheringOperationalState.On)
                            throw new ShareException("err_hotspot_start", "stopped after routing");
                    }
                }
                catch
                {
                    // Don't leave a hotspot running that bypasses the VPN.
                    try { Stop(); } catch (Exception) { } // the first error is the one worth reporting
                    throw;
                }
            }
            else
            {
                to = s.LanOutputs.FirstOrDefault(a => a.Id == r.Output);
                if (to == null) throw new ShareException("err_no_output");
                if (State.Output == ShareRequest.Hotspot && s.HotspotOn) StopHotspot(HotspotManager(s.Physical));
                State.Save(from.Id, to.Id);
                ShareWithIcs(from, to);
            }
        }

        /// <summary>Turns off what this app turned on. Sharing that was set up elsewhere is left alone.</summary>
        public static bool Stop()
        {
            if (!IsAdmin()) throw new ShareException("err_admin");
            string source = State.Source, output = State.Output;
            if (source == null || output == null) return false;
            Snapshot s = TakeSnapshot();
            foreach (IcsConnection c in IcsConnections())
            {
                if (!c.Shared) continue;
                Adapter a = Match(s, c);
                string id = a != null ? a.Id : c.Id;
                if (id == source || id == output || (output == ShareRequest.Hotspot && a != null && a.IsHotspot)) c.Disable();
            }
            if (output == ShareRequest.Hotspot && s.HasWifi && s.HotspotOn) StopHotspot(HotspotManager(s.Physical));
            State.Clear();
            return true;
        }

        /// <summary>True when Windows is really sharing the adapter this app was asked to share, and it is connected.</summary>
        public static bool IsActive(Snapshot s)
        {
            if (State.Source == null) return false;
            Adapter source = s.ById(State.Source);
            if (source == null || !source.Up) return false;
            if (State.Output == ShareRequest.Hotspot)
            {
                if (!s.HotspotOn) return false;
                if (!source.IsVpn) return s.IcsPublicId == null || s.IcsPublicId == source.Id;
                Adapter spot = s.ById(s.IcsPrivateId);
                return s.IcsRunning && s.IcsPublicId == source.Id && spot != null && spot.IsHotspot;
            }
            return s.IcsRunning && s.IcsPublicId == source.Id && s.IcsPrivateId == State.Output;
        }
    }

    /// <summary>Remembers what the app turned on, so Stop and the uninstaller undo exactly that.</summary>
    public static class State
    {
        public static string Source { get { return Settings.Get("activeSource", null); } }
        public static string Output { get { return Settings.Get("activeOutput", null); } }
        public static void Save(string source, string output)
        {
            Settings.Set("activeSource", source);
            Settings.Set("activeOutput", output);
        }
        public static void Clear() { Settings.Set("activeSource", null); Settings.Set("activeOutput", null); }
    }

    public static class Settings
    {
        const string Path = @"Software\ShareVPN";

        public static string Get(string name, string fallback)
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Path))
                return k == null ? fallback : (k.GetValue(name) as string ?? fallback);
        }

        public static void Set(string name, string value)
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Path))
            {
                if (value == null) k.DeleteValue(name, false); else k.SetValue(name, value);
            }
        }
    }
}
