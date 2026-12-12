<p align="center"><img src="assets/icon.png" width="128" alt="Share VPN icon"></p>

# Share VPN for Windows

**English** | [فارسی](docs/README.fa.md)

**⬇ [Download the installer (.exe)](https://github.com/plaipa/windows-vpn-share/releases/latest)**

Share your PC's **VPN** with a **PlayStation**, other devices on a LAN cable, or phones on a **Wi-Fi hotspot**. This is the Windows version of [Share VPN for macOS](https://github.com/plaipa/mac-vpn-share).

<p align="center"><img src="docs/screenshot-en.png" width="480" alt="Share VPN window"></p>

> **Beta:** the window, VPN detection code and installer have been tried, but sharing a real VPN with real devices hasn't been confirmed yet. Reports are welcome.

- Wi-Fi internet → LAN port, LAN internet → Wi-Fi hotspot, or Wi-Fi internet → Wi-Fi hotspot
- Finds the VPN automatically, or you pick one, or you share the direct connection
- Sets the hotspot's name and password
- Applies the sharing again when the VPN reconnects, while the app is open
- English and Persian (فارسی), with right-to-left layout

## Which VPNs work?

Share VPN shares a VPN that is **already connected**; it doesn't connect the VPN for you. It is designed for any VPN that creates a network adapter:

| VPN | How you connect it |
|---|---|
| IKEv2, L2TP, SSTP, PPTP | Windows Settings → Network & internet → VPN |
| WireGuard | WireGuard app |
| OpenVPN | OpenVPN app |
| V2Ray-type apps | Only in TUN mode, not proxy mode |

## Install

1. Download `Share-VPN-Setup-<version>.exe` from the [latest release](https://github.com/plaipa/windows-vpn-share/releases/latest).
2. Run it and press **Install**. The installer isn't code-signed, so Windows SmartScreen may warn you: choose **More info → Run anyway**. You can compare the file's SHA-256 with the one in the release notes first.

**Smart App Control:** if this Windows 11 protection is on, it can block Share VPN completely, with no *Run anyway* button, because the app isn't code-signed. [Windows can't make an exception for one app](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions).

Requires 64-bit Windows 10 or 11. To remove it, use *Settings → Apps → Installed apps*.

## Use

1. **Connect your VPN** on the PC.
2. Open **Share VPN**. Windows asks for administrator rights, because sharing a connection needs them.
3. Under **Connection to share**, keep *VPN (auto-detect)* or pick the adapter.
4. Under **Share it with**, choose the Wi-Fi hotspot or a LAN port.
5. Press **Apply**, then connect the device. On a LAN cable, leave its network on automatic (DHCP).

## Limitations

- **One output at a time.** Windows shares with either a LAN port or the hotspot, not both.
- **The port the internet comes in on can't be the output.** Wi-Fi is the exception, if the card can run a hotspot while connected.
- **WireGuard:** if devices get no internet, edit the tunnel and turn off *Block untunneled traffic (kill-switch)*. It also blocks the devices you share with.
- **Not a kill switch.** If the VPN drops, shared devices should lose internet, but this isn't verified in every situation. With the hotspot, there is also a short moment between it starting and the VPN routing being applied.
- **If no VPN is connected, Apply changes nothing**, so devices aren't moved to the direct connection by accident.
- **After a restart,** open the app and press Apply again.
- **Other connection sharing is replaced.** Windows allows one shared connection, so Apply turns off any other Internet Connection Sharing on the PC.
- **PlayStation NAT type** will likely be *Strict* (Type 3). If it's slow, set the console's MTU to 1280.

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
