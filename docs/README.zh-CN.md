<p align="center"><img src="banner-en.png" alt="Share VPN Windows 版：在电脑上连接一次 VPN，然后通过网线或 Wi-Fi 热点共享给游戏主机、手机或笔记本电脑"></p>

<h1 align="center">Share VPN Windows 版</h1>

<p align="center">
  <a href="https://github.com/plaipa/windows-vpn-share/releases"><b>⬇ 下载 Windows 10/11 版</b></a> ·
  <a href="https://github.com/plaipa/mac-vpn-share">macOS 版</a>
</p>

<p align="center">
  <a href="../README.md">English</a> ·
  <b>简体中文</b> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.fa.md">فارسی</a>
</p>

游戏主机和许多电视无法运行 VPN 应用。Share VPN 让它们使用你电脑上的 VPN：在 Windows 中连接 VPN，选择 **LAN 端口**或 **Wi-Fi 热点**，然后点击 **Apply**。其他设备上无需安装任何东西。

应用界面提供英语和波斯语。本指南中的按钮名称保留英文。

> 窗口、VPN 检测和安装程序已经试用过，但与真实设备共享真实 VPN 的效果尚未得到确认。如果你试用了，请[告诉我们哪些能用、哪些不能用](https://github.com/plaipa/windows-vpn-share/issues)。

## 用途

| 电脑上网方式 | VPN 共享方式 | 例如 |
|---|---|---|
| Wi-Fi | LAN 端口 | 用网线连接的 PlayStation |
| 网线 | Wi-Fi 热点 | 手机、平板和笔记本电脑 |
| Wi-Fi | Wi-Fi 热点 | 同上，前提是无线网卡能同时做这两件事 |

- **自动查找 VPN。** 你也可以自己选择网络适配器，或共享直连网络。
- **设置热点，** 包括名称和密码。
- **VPN 重新连接后再次应用共享，** 前提是应用保持打开。
- **避免常见失误：** 如果没有连接 VPN，点击 Apply 不会更改任何设置。
- **免费开源，** 没有广告，也不跟踪用户。

## 开始使用

1. 在电脑上**连接 VPN**。
2. 打开 **Share VPN**。Windows 会请求管理员权限，因为共享连接需要此权限。
3. 在 **Connection to share** 中保留 *VPN (auto-detect)*，或选择适配器。
4. 在 **Share it with** 中选择 Wi-Fi 热点或 LAN 端口。
5. 点击 **Apply**，然后连接设备。使用网线时，请让设备的网络保持自动获取（DHCP）。

要恢复正常，请点击 **Stop sharing**。

<p align="center"><img src="screenshot-en.png" width="420" alt="Share VPN"></p>

## 支持哪些 VPN？

Share VPN 共享的是**已经连接**的 VPN，它不会替你连接 VPN。它适用于会创建网络适配器的 VPN：

| VPN | 连接方式 |
|---|---|
| IKEv2, L2TP, SSTP, PPTP | Windows 设置 → 网络和 Internet → VPN |
| WireGuard | WireGuard 应用 |
| OpenVPN | OpenVPN 应用 |
| V2Ray 类应用 | 仅支持 TUN 模式，不支持代理模式 |

## 安装

需要 64 位 Windows 10 或 11。

1. 从 [Releases](https://github.com/plaipa/windows-vpn-share/releases) 下载 `Share-VPN-Setup-<version>.exe`。
2. 运行它并点击 **Install**。

卸载：*设置 → 应用 → 安装的应用*。

### 如果 Windows 阻止安装或显示错误

安装程序没有数字签名，因此 Windows 可能会阻止它。Windows 的提示可能以你的系统语言显示。

| 你看到的内容 | 处理方法 |
|---|---|
| **“Windows protected your PC”**（SmartScreen） | 点击 **More info**，再点击 **Run anyway**。 |
| 被 **Smart App Control** 阻止，且没有 *Run anyway* 按钮 | 请看[下文](#smart-app-control)。 |
| 浏览器阻止下载 | 打开浏览器的下载列表，选择保留该文件。 |
| Windows 请求管理员权限 | 选择同意。没有管理员账户就无法安装。 |
| **“Setup couldn't finish”**，并提示 Share VPN 已打开 | 关闭 Share VPN，然后再次点击 **Install**。 |
| **“Setup couldn't finish”**，并显示其他信息 | 重启电脑后再试。如果仍然出现，请[提交 issue](https://github.com/plaipa/windows-vpn-share/issues)，并附上完整的错误文字和 Windows 版本。 |

只有当文件来自[本项目的 Releases 页面](https://github.com/plaipa/windows-vpn-share/releases)时才继续。要进行核对，请在下载文件夹中用 PowerShell 运行以下命令，并将结果与发布说明中的 SHA-256 比较：

```powershell
Get-FileHash .\Share-VPN-Setup-*.exe
```

#### Smart App Control

Windows 11 的这项保护会阻止它不认识的未签名应用，而且[无法为单个应用设置例外](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions)。你可以：

- **保持开启，** 在另一台电脑上使用 Share VPN，或等待签名版本。这是更安全的选择。
- **将其关闭：** *Windows 安全中心 → 应用和浏览器控制 → Smart App Control*。这会降低对所有应用的防护，而不只是这一个。微软表示，近期的 Windows 更新允许重新开启它而无需重装系统，因此请先更新 Windows。重新开启后，Share VPN 可能会再次被阻止。

## 注意事项

- **一次只能使用一个输出。** Windows 只能通过 LAN 端口或热点共享，不能同时使用两者。
- **接入互联网的端口不能用作输出。** Wi-Fi 例外，前提是网卡能在联网的同时开启热点。
- **它不是 kill switch。** VPN 断开后，共享设备应当断网，但并未在所有情况下验证。使用热点时，从热点启动到 VPN 路由生效之间也有短暂的间隔。
- **重启电脑后，** 请打开应用并再次点击 Apply。
- **会替换其他网络共享。** Windows 只允许一个共享连接，因此 Apply 会关闭电脑上的其他 Internet 连接共享。

### 遇到问题时

- **WireGuard 已连接，但设备无法上网：** 编辑隧道并关闭 *Block untunneled traffic (kill-switch)*。它也会阻止你共享的设备。
- **PlayStation 速度慢：** 将主机的 MTU 设为 1280。其 NAT 类型很可能是 *Strict*（类型 3）。
- **仍未解决？** 请[提交 issue](https://github.com/plaipa/windows-vpn-share/issues)，注明 Windows 版本、VPN 类型以及应用显示的内容。

## 法律与隐私

- 本应用不收集数据，也没有分析功能，只会更改电脑的网络设置。
- 使用 VPN 或共享连接可能受到法律、VPN 服务商条款或所在网络规定的限制。遵守这些规定是你的责任。
- PlayStation、Windows、WireGuard 和 OpenVPN 是其各自所有者的商标。本项目与它们没有关联。
- 采用 [MIT](../LICENSE) 许可证，不提供任何担保。

工作原理、从源代码构建以及代码签名政策请见[英文 README](../README.md#how-it-works)，内容以英文版为准。
