// English / Persian texts of the app.
using System.Collections.Generic;

namespace ShareVPN
{
    public static class Strings
    {
        public const string ProjectUrl = "https://github.com/plaipa/windows-vpn-share";
        public const string DownloadUrl = ProjectUrl + "/releases/latest";

        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            { "title", T("Share VPN", "اشتراک VPN") },
            { "subtitle", T("Share this PC's VPN with a PlayStation, LAN devices or a Wi-Fi hotspot",
                            "اشتراک VPN این کامپیوتر با پلی‌استیشن، دستگاه‌های لن یا هات‌اسپات وای‌فای") },
            { "tab_settings", T("Settings", "تنظیمات") },
            { "tab_help", T("Help", "راهنما") },

            { "status", T("Status", "وضعیت") },
            { "vpn", T("VPN", "VPN") },
            { "vpn_none", T("Not connected", "وصل نیست") },
            { "vpn_split", T("Connected, but not the default route", "وصل است، ولی مسیر پیش‌فرض نیست") },
            { "source", T("Internet source", "منبع اینترنت") },
            { "source_none", T("No internet", "اینترنت نیست") },
            { "sharing", T("Sharing", "اشتراک") },
            { "sharing_off", T("Off", "خاموش") },
            { "sharing_on", T("On: {0}", "روشن: {0}") },
            { "sharing_lost", T("Interrupted: press Apply", "قطع شده: «اعمال» را بزنید") },
            { "clients", T("{0} connected", "{0} دستگاه وصل") },

            { "from_box", T("Connection to share", "اتصالی که به اشتراک گذاشته می‌شود") },
            { "route_auto", T("VPN (auto-detect)", "VPN (تشخیص خودکار)") },
            { "route_direct", T("Direct, without VPN", "مستقیم، بدون VPN") },
            { "route_missing", T("not connected", "وصل نیست") },
            { "to_box", T("Share it with", "اشتراک با") },
            { "out_hotspot", T("Wi-Fi hotspot", "هات‌اسپات وای‌فای") },
            { "out_lan", T("LAN: {0}", "لن: {0}") },
            { "out_nocable", T("cable not connected", "کابل وصل نیست") },
            { "out_none", T("No Wi-Fi card or free LAN port found", "کارت وای‌فای یا پورت لن آزاد پیدا نشد") },
            { "ssid", T("Hotspot name", "نام هات‌اسپات") },
            { "pass", T("Password", "رمز") },
            { "auto", T("Apply again automatically when the VPN reconnects (while this app is open)",
                        "بعد از وصل شدن دوباره VPN خودکار اعمال شود (تا وقتی اپ باز است)") },

            { "apply", T("Apply", "اعمال") },
            { "stop", T("Stop sharing", "توقف اشتراک") },
            { "refresh", T("Refresh", "تازه‌سازی") },
            { "working", T("Working…", "در حال انجام…") },

            { "ok_applied", T("Done: devices on {1} now go through {0}.", "انجام شد: دستگاه‌های {1} حالا از {0} عبور می‌کنند.") },
            { "ok_stopped", T("Done: sharing is off.", "انجام شد: اشتراک خاموش شد.") },
            { "ok_nothing", T("This app isn't sharing anything right now.", "این اپ الان چیزی را به اشتراک نگذاشته است.") },

            { "err_admin", T("Run the app as administrator.", "اپ را با دسترسی ادمین (Run as administrator) اجرا کنید.") },
            { "err_no_vpn", T("No VPN detected, so nothing was changed. Connect the VPN first, or pick its adapter or Direct.",
                              "VPN پیدا نشد و چیزی تغییر نکرد. اول VPN را وصل کنید، یا رابط آن یا «مستقیم» را انتخاب کنید.") },
            { "err_no_internet", T("This PC has no internet connection.", "این کامپیوتر به اینترنت وصل نیست.") },
            { "err_no_output", T("That LAN adapter isn't available. Choose another output.", "این رابط لن در دسترس نیست. خروجی دیگری انتخاب کنید.") },
            { "err_no_wifi", T("The hotspot needs a Wi-Fi card, and this PC doesn't have one turned on.", "هات‌اسپات به کارت وای‌فای روشن نیاز دارد و روی این کامپیوتر پیدا نشد.") },
            { "err_ssid", T("The hotspot name must be 1 to 32 characters (fewer in Persian).", "نام هات‌اسپات باید ۱ تا ۳۲ حرف باشد (با حروف فارسی کمتر).") },
            { "err_pass", T("The hotspot password must be 8 to 63 English letters, digits or symbols.", "رمز هات‌اسپات باید ۸ تا ۶۳ حرف انگلیسی، عدد یا نشانه باشد.") },
            { "err_hotspot_capability", T("Windows doesn't allow a hotspot on this connection.", "ویندوز روی این اتصال اجازهٔ هات‌اسپات نمی‌دهد.") },
            { "err_hotspot_start", T("Windows couldn't start the hotspot. Check that Wi-Fi is on.", "ویندوز نتوانست هات‌اسپات را روشن کند. روشن بودن وای‌فای را بررسی کنید.") },
            { "err_hotspot_stop", T("Windows couldn't turn the hotspot off.", "ویندوز نتوانست هات‌اسپات را خاموش کند.") },
            { "err_hotspot_adapter", T("The hotspot started but its adapter didn't appear.", "هات‌اسپات روشن شد ولی رابط شبکه‌اش پیدا نشد.") },
            { "err_ics_missing", T("Internet Connection Sharing isn't available on this Windows.", "قابلیت Internet Connection Sharing روی این ویندوز در دسترس نیست.") },
            { "err_ics_service", T("The Windows service \"Internet Connection Sharing (ICS)\" couldn't start. It may be disabled.", "سرویس «Internet Connection Sharing (ICS)» ویندوز اجرا نشد. شاید غیرفعال شده باشد.") },
            { "err_ics_adapter", T("Windows can't share this adapter:", "ویندوز نمی‌تواند این رابط را به اشتراک بگذارد:") },
            { "err_ics_enable", T("Windows refused to turn sharing on.", "ویندوز اشتراک را روشن نکرد.") },
            { "err_ics_verify", T("Windows accepted the settings but sharing didn't turn on.", "ویندوز تنظیمات را پذیرفت ولی اشتراک روشن نشد.") },
            { "err_unknown", T("Unexpected error.", "خطای غیرمنتظره.") },

            { "developer", T("Developer", "توسعه‌دهنده") },
            { "download", T("Download latest version", "دانلود آخرین نسخه") },
            { "github", T("GitHub", "گیت‌هاب") },

            // installer
            { "setup_title", T("Share VPN Setup", "نصب Share VPN") },
            { "setup_intro", T("Share your PC's VPN with a PlayStation, LAN devices or a Wi-Fi hotspot.", "VPN کامپیوترتان را با پلی‌استیشن، دستگاه‌های لن یا هات‌اسپات وای‌فای به اشتراک بگذارید.") },
            { "setup_folder", T("Install folder", "پوشهٔ نصب") },
            { "setup_desktop", T("Create a desktop shortcut", "ساخت میانبر روی دسکتاپ") },
            { "setup_install", T("Install", "نصب") },
            { "setup_open", T("Open Share VPN", "باز کردن Share VPN") },
            { "setup_close", T("Close", "بستن") },
            { "setup_done", T("Share VPN is installed. You can find it in the Start menu.", "Share VPN نصب شد. از منوی Start می‌توانید بازش کنید.") },
            { "setup_running", T("Share VPN is open. Close it, then try again.", "Share VPN باز است. آن را ببندید و دوباره امتحان کنید.") },
            { "setup_remove_ask", T("Turn off sharing and remove Share VPN from this PC?", "اشتراک خاموش و Share VPN از این کامپیوتر حذف شود؟") },
            { "setup_removed", T("Share VPN was removed.", "Share VPN حذف شد.") },
            { "setup_stop_failed", T("Sharing couldn't be turned off, so nothing was removed. Open Share VPN and press Stop sharing first.", "اشتراک خاموش نشد، برای همین چیزی حذف نشد. اول Share VPN را باز کنید و «توقف اشتراک» را بزنید.") },
            { "setup_failed", T("Setup couldn't finish:", "نصب کامل نشد:") },
        };

        static string[] T(string en, string fa) { return new[] { en, fa }; }

        public static string Get(string key, bool fa)
        {
            string[] v;
            return Table.TryGetValue(key, out v) ? v[fa ? 1 : 0] : key;
        }

        /// <summary>Help tab: heading, body, heading, body...</summary>
        public static string[] Help(bool fa) { return fa ? HelpFa : HelpEn; }

        static readonly string[] HelpEn =
        {
            "What it does",
            "Devices that get internet from this PC normally may not use its VPN. Share VPN makes Windows share the VPN connection itself, so a PlayStation, a computer on the cable or phones on the hotspot go through the VPN.",
            "How to use",
            "1. Connect your VPN on this PC, with any app or with Windows' own VPN settings.\n2. Under \"Connection to share\", leave VPN (auto-detect) or pick the adapter.\n3. Under \"Share it with\", choose the Wi-Fi hotspot or a LAN port.\n4. Press Apply.\n5. Connect the device: join the hotspot, or plug in the cable and leave its network on automatic (DHCP).",
            "Which directions work?",
            "• Wi-Fi internet → LAN port\n• LAN internet → Wi-Fi hotspot\n• Wi-Fi internet → Wi-Fi hotspot, if the Wi-Fi card supports both at once (most do)\n• USB phone internet → LAN port or hotspot\n\nWindows can share with one output at a time. The port the internet comes in on can't also be the output.",
            "Which VPNs work?",
            "Any VPN that creates a network adapter: IKEv2, L2TP, SSTP and PPTP from Windows settings, WireGuard, OpenVPN, and V2Ray-type apps in TUN mode. Share VPN shares a VPN that is already connected; it doesn't connect the VPN for you. Apps that only set a proxy can't be shared this way.",
            "WireGuard",
            "If shared devices get no internet, open the tunnel in the WireGuard app, choose Edit and turn off \"Block untunneled traffic (kill-switch)\". That option also blocks the devices you share with.",
            "Split tunnel",
            "If the VPN covers only some addresses, auto-detect won't choose it. Pick its adapter from the list instead.",
            "Notes",
            "• If the VPN drops, shared devices should lose internet, but this isn't verified in every situation. Don't rely on it as a kill switch.\n• Sharing stays on after you close the app. Press Stop sharing to turn it off.\n• After a restart, open the app and press Apply again.\n• Windows turns the hotspot off after a few minutes with no device connected.\n• The shared LAN port gets the address 192.168.137.1 while sharing is on.\n• A PlayStation's NAT type will likely be Strict (Type 3). If it's slow, set its MTU to 1280.",
            "Legal and privacy",
            "Share VPN doesn't provide a VPN service and collects no data. It only changes network settings on this PC. Using a VPN or sharing a connection may be restricted by law, by your VPN provider's terms or by your network's rules; you are responsible for complying with them. Provided as is, without warranty (MIT license). PlayStation, Windows, WireGuard and OpenVPN are trademarks of their owners; this project is not affiliated with them.",
        };

        static readonly string[] HelpFa =
        {
            "چه کار می‌کند؟",
            "دستگاه‌هایی که از این کامپیوتر اینترنت می‌گیرند معمولاً از VPN آن رد نمی‌شوند. Share VPN کاری می‌کند که ویندوز خود اتصال VPN را به اشتراک بگذارد، تا پلی‌استیشن، کامپیوتر روی کابل شبکه یا گوشی روی هات‌اسپات از VPN رد شوند.",
            "طرز استفاده",
            "۱. VPN را روی همین کامپیوتر وصل کنید؛ با هر اپی یا با تنظیمات VPN خود ویندوز.\n۲. در «اتصالی که به اشتراک گذاشته می‌شود» گزینهٔ VPN (تشخیص خودکار) را نگه دارید یا رابط آن را انتخاب کنید.\n۳. در «اشتراک با» هات‌اسپات وای‌فای یا یک پورت لن را انتخاب کنید.\n۴. «اعمال» را بزنید.\n۵. دستگاه را وصل کنید: به هات‌اسپات وصل شوید، یا کابل را بزنید و شبکه‌اش را روی خودکار (DHCP) بگذارید.",
            "کدام حالت‌ها کار می‌کند؟",
            "• اینترنت از وای‌فای، خروجی به پورت لن\n• اینترنت از لن، خروجی به هات‌اسپات وای‌فای\n• اینترنت از وای‌فای، خروجی به هات‌اسپات وای‌فای، اگر کارت وای‌فای هر دو را همزمان پشتیبانی کند (بیشترشان می‌کنند)\n• اینترنت گوشی با USB، خروجی به لن یا هات‌اسپات\n\nویندوز هر بار فقط با یک خروجی اشتراک می‌گذارد. پورتی که اینترنت از آن می‌آید نمی‌تواند خروجی هم باشد.",
            "با کدام VPNها کار می‌کند؟",
            "هر VPN که رابط شبکه بسازد: IKEv2، L2TP، SSTP و PPTP در تنظیمات ویندوز، WireGuard، OpenVPN و اپ‌های نوع V2Ray در حالت TUN. این اپ VPNی را که از قبل وصل است به اشتراک می‌گذارد و خودش VPN را وصل نمی‌کند. اپ‌هایی که فقط پروکسی تنظیم می‌کنند به این روش قابل اشتراک نیستند.",
            "WireGuard",
            "اگر دستگاه‌ها اینترنت نداشتند، در اپ WireGuard تونل را Edit کنید و گزینهٔ «Block untunneled traffic (kill-switch)» را خاموش کنید. این گزینه دستگاه‌های اشتراکی را هم مسدود می‌کند.",
            "Split tunnel",
            "اگر VPN فقط بخشی از آدرس‌ها را بپوشاند، تشخیص خودکار آن را انتخاب نمی‌کند. رابط آن را از لیست انتخاب کنید.",
            "نکته‌ها",
            "• با قطع VPN اینترنت دستگاه‌های اشتراکی باید قطع شود، ولی این در همهٔ شرایط تأیید نشده است. به‌عنوان kill switch روی آن حساب نکنید.\n• با بستن اپ، اشتراک روشن می‌ماند. برای خاموش کردن «توقف اشتراک» را بزنید.\n• بعد از ری‌استارت، اپ را باز کنید و دوباره «اعمال» را بزنید.\n• اگر چند دقیقه دستگاهی وصل نباشد، ویندوز هات‌اسپات را خاموش می‌کند.\n• تا وقتی اشتراک روشن است، آدرس پورت لن خروجی 192.168.137.1 می‌شود.\n• نوع NAT پلی‌استیشن احتمالاً Strict (Type 3) می‌شود. اگر کند بود، MTU آن را روی ۱۲۸۰ بگذارید.",
            "نکات حقوقی و حریم خصوصی",
            "این اپ سرویس VPN ارائه نمی‌دهد و هیچ داده‌ای جمع نمی‌کند؛ فقط تنظیمات شبکهٔ همین کامپیوتر را عوض می‌کند. استفاده از VPN یا اشتراک اتصال ممکن است طبق قانون، شرایط ارائه‌دهندهٔ VPN یا قوانین شبکه محدود باشد و رعایت آن‌ها بر عهدهٔ شماست. بدون ضمانت و «همان‌طور که هست» ارائه می‌شود (لایسنس MIT). PlayStation، Windows، WireGuard و OpenVPN علامت تجاری صاحبان خودشان هستند و این پروژه وابسته به آن‌ها نیست.",
        };
    }
}
