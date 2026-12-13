<p align="center"><img src="docs/banner-en.png" alt="Share VPN for Windows: connect your VPN once on the PC, then share it with a console, phone or laptop, over a LAN cable or a Wi-Fi hotspot"></p>

<h1 align="center">Share VPN for Windows</h1>

<p align="center">
  <a href="https://github.com/plaipa/windows-vpn-share/releases"><b>⬇ Download for Windows 10/11</b></a> ·
  <a href="https://github.com/plaipa/mac-vpn-share">macOS version</a>
</p>

<p align="center">
  <b>English</b> ·
  <a href="docs/README.zh-CN.md">简体中文</a> ·
  <a href="docs/README.es.md">Español</a> ·
  <a href="docs/README.ar.md">العربية</a> ·
  <a href="docs/README.fr.md">Français</a> ·
  <a href="docs/README.pt-BR.md">Português</a> ·
  <a href="docs/README.ru.md">Русский</a> ·
  <a href="docs/README.fa.md">فارسی</a>
</p>

<p align="center">
  <a href="https://github.com/plaipa/windows-vpn-share/actions/workflows/build.yml"><img src="https://github.com/plaipa/windows-vpn-share/actions/workflows/build.yml/badge.svg?branch=main" alt="Build status"></a>
</p>

Consoles and many TVs can't run a VPN app. Share VPN lets them use the one on your PC: connect the VPN in Windows, choose a **LAN port** or the **Wi-Fi hotspot**, and press **Apply**. There is nothing to install on the other device.

> [!NOTE]
> The window, VPN detection code and installer have been tried, but sharing a real VPN with real devices hasn't been confirmed yet. If you try it, please [tell us what worked and what didn't](https://github.com/plaipa/windows-vpn-share/issues).

## What you can do with it

| Your PC gets internet from | Share the VPN through | For example |
|---|---|---|
| Wi-Fi | LAN port | A PlayStation connected by cable |
| LAN cable | Wi-Fi hotspot | Phones, tablets and laptops |
| Wi-Fi | Wi-Fi hotspot | The same, if your Wi-Fi card can do both at once |

- **Finds the VPN for you.** You can also pick the adapter yourself, or share the direct connection.
- **Sets up the hotspot**, including its name and password.
- **Applies the sharing again** when the VPN reconnects, while the app is open.
- **Protects against a common mistake:** if no VPN is connected, Apply changes nothing.
- **Speaks English and Persian** (فارسی), with a right-to-left layout.
- **Free and open source**, with no ads or tracking.

## Get started

<img src="docs/screenshot-en.png" width="360" align="right" alt="Share VPN window with the status, the connection to share, the hotspot settings and the Apply button">

1. **Connect your VPN** on the PC.
2. Open **Share VPN**. Windows asks for administrator rights, because sharing a connection needs them.
3. Under **Connection to share**, keep *VPN (auto-detect)* or pick the adapter.
4. Under **Share it with**, choose the Wi-Fi hotspot or a LAN port.
5. Press **Apply**, then connect the device. On a LAN cable, leave its network on automatic (DHCP).

To go back to normal, press **Stop sharing**.

<br clear="both">

## Which VPNs work?

Share VPN shares a VPN that is **already connected**; it doesn't connect the VPN for you. It is designed for any VPN that creates a network adapter:

| VPN | How you connect it |
|---|---|
| IKEv2, L2TP, SSTP, PPTP | Windows Settings → Network & internet → VPN |
| WireGuard | WireGuard app |
| OpenVPN | OpenVPN app |
| V2Ray-type apps | Only in TUN mode, not proxy mode |

## Install

Requires 64-bit Windows 10 or 11.

1. Download `Share-VPN-Setup-<version>.exe` from [Releases](https://github.com/plaipa/windows-vpn-share/releases).
2. Run it and press **Install**.

To remove it, use *Settings → Apps → Installed apps*.

### If Windows blocks the installer or shows an error

The installer isn't code-signed, so Windows may stop it. Find the message you see:

| What you see | What to do |
|---|---|
| **"Windows protected your PC"** (SmartScreen) | Press **More info**, then **Run anyway**. |
| **Smart App Control** blocked it, and there is no *Run anyway* button | See [below](#smart-app-control). |
| Your browser stops the download | Open the browser's download list and choose to keep the file. |
| Windows asks for administrator rights | Press **Yes**. Without an administrator account, the app can't be installed. |
| **"Setup couldn't finish"** and a message that Share VPN is open | Close Share VPN and press **Install** again. |
| **"Setup couldn't finish"** with another message | Restart the PC and try again. If it repeats, [open an issue](https://github.com/plaipa/windows-vpn-share/issues) with the exact text and your Windows version. |

Only continue if you downloaded the file from [this project's Releases page](https://github.com/plaipa/windows-vpn-share/releases). To check it, run this in PowerShell in the download folder and compare the result with the SHA-256 in the release notes:

```powershell
Get-FileHash .\Share-VPN-Setup-*.exe
```

#### Smart App Control

This Windows 11 protection blocks unsigned apps it doesn't recognize, and [Windows can't make an exception for one app](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions). You can:

- **Leave it on** and use Share VPN on another PC, or wait for a signed version. This is the safer choice.
- **Turn it off** in *Windows Security → App & browser control → Smart App Control settings*. This lowers protection for every app, not only this one. Microsoft says recent Windows updates let you turn it back on without reinstalling Windows, so update Windows first. Share VPN may be blocked again once it is back on.

## Good to know

- **One output at a time.** Windows shares with either a LAN port or the hotspot, not both.
- **The port the internet comes in on can't be the output.** Wi-Fi is the exception, if the card can run a hotspot while connected.
- **Not a kill switch.** If the VPN drops, shared devices should lose internet, but this isn't verified in every situation. With the hotspot, there is also a short moment between it starting and the VPN routing being applied.
- **After a restart,** open the app and press Apply again.
- **Other connection sharing is replaced.** Windows allows one shared connection, so Apply turns off any other Internet Connection Sharing on the PC.

### If something doesn't work

- **WireGuard is connected, but devices get no internet:** edit the tunnel and turn off *Block untunneled traffic (kill-switch)*. It also blocks the devices you share with.
- **PlayStation is slow:** set the console's MTU to 1280. Its NAT type will likely be *Strict* (Type 3).
- **Still stuck?** [Open an issue](https://github.com/plaipa/windows-vpn-share/issues) with your Windows version, VPN type and what the app shows.

## How it works

The app uses two features built into Windows and adds no driver or service:

1. **Internet Connection Sharing (ICS)** shares the VPN's adapter with the LAN port or the hotspot's adapter. It also gives the devices their addresses (192.168.137.x).
2. **Mobile Hotspot** creates the Wi-Fi network. The app then moves its sharing from the physical connection to the VPN.

The network code is in [`src/Engine.cs`](src/Engine.cs).

## Build from source

No Visual Studio or SDK is needed; the script uses the C# compiler that ships with Windows.

```powershell
git clone https://github.com/plaipa/windows-vpn-share.git
cd windows-vpn-share
powershell -ExecutionPolicy Bypass -File build.ps1
```

The app and the installer appear in `dist\`.

## Code signing policy

**Current releases are not signed.** We plan to apply for free open source code signing from [SignPath.io](https://about.signpath.io/), with a certificate from [SignPath Foundation](https://signpath.org/). If the project is accepted, this section and the release notes will say which releases are signed.

- Author, reviewer and release approver: [plaipa](https://github.com/plaipa)
- Only files that GitHub Actions builds from this repository's source will be signed, and each release is approved by hand.
- Privacy policy: this program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

## Legal and privacy

- The app collects no data and has no analytics. It only changes network settings on your PC.
- Using a VPN or sharing a connection may be restricted by law, by your VPN provider's terms or by your network's rules. You are responsible for complying with them.
- PlayStation, Windows, WireGuard and OpenVPN are trademarks of their owners. This project is not affiliated with them.

## License

[MIT](LICENSE). No warranty: it changes system network settings, so use it at your own risk.
