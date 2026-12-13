<p align="center"><img src="banner-en.png" alt="Share VPN para Windows: conecta tu VPN una vez en el PC y compártela con una consola, un móvil o un portátil, por cable LAN o punto de acceso Wi-Fi"></p>

<h1 align="center">Share VPN para Windows</h1>

<p align="center">
  <a href="https://github.com/plaipa/windows-vpn-share/releases"><b>⬇ Descargar para Windows 10/11</b></a> ·
  <a href="https://github.com/plaipa/mac-vpn-share">Versión para macOS</a>
</p>

<p align="center">
  <a href="../README.md">English</a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <b>Español</b> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.fa.md">فارسی</a>
</p>

Las consolas y muchos televisores no pueden ejecutar una app de VPN. Share VPN les permite usar la de tu PC: conecta la VPN en Windows, elige un **puerto LAN** o el **punto de acceso Wi-Fi** y pulsa **Apply**. No hay que instalar nada en el otro dispositivo.

La aplicación está en inglés y persa. Esta guía usa los nombres de los botones en inglés.

> Se han probado la ventana, la detección de la VPN y el instalador, pero todavía no se ha confirmado el uso compartido de una VPN real con dispositivos reales. Si la pruebas, [cuéntanos qué funcionó y qué no](https://github.com/plaipa/windows-vpn-share/issues).

## Para qué sirve

| Tu PC recibe internet por | Comparte la VPN por | Por ejemplo |
|---|---|---|
| Wi-Fi | Puerto LAN | Una PlayStation conectada por cable |
| Cable LAN | Punto de acceso Wi-Fi | Móviles, tabletas y portátiles |
| Wi-Fi | Punto de acceso Wi-Fi | Lo mismo, si tu tarjeta Wi-Fi puede hacer las dos cosas a la vez |

- **Encuentra la VPN por ti.** También puedes elegir el adaptador o compartir la conexión directa.
- **Configura el punto de acceso,** con su nombre y contraseña.
- **Vuelve a aplicar el uso compartido** cuando la VPN se reconecta, mientras la app esté abierta.
- **Evita un error habitual:** si no hay ninguna VPN conectada, Apply no cambia nada.
- **Gratis y de código abierto,** sin anuncios ni rastreo.

## Primeros pasos

1. **Conecta tu VPN** en el PC.
2. Abre **Share VPN**. Windows pide permisos de administrador porque son necesarios para compartir una conexión.
3. En **Connection to share**, deja *VPN (auto-detect)* o elige el adaptador.
4. En **Share it with**, elige el punto de acceso Wi-Fi o un puerto LAN.
5. Pulsa **Apply** y conecta el dispositivo. Con cable LAN, deja su red en automático (DHCP).

Para volver a la normalidad, pulsa **Stop sharing**.

<p align="center"><img src="screenshot-en.png" width="420" alt="Share VPN"></p>

## ¿Qué VPN funcionan?

Share VPN comparte una VPN que **ya está conectada**; no la conecta por ti. Está pensada para cualquier VPN que cree un adaptador de red:

| VPN | Cómo se conecta |
|---|---|
| IKEv2, L2TP, SSTP, PPTP | Configuración de Windows → Red e Internet → VPN |
| WireGuard | App WireGuard |
| OpenVPN | App OpenVPN |
| Apps de tipo V2Ray | Solo en modo TUN, no en modo proxy |

## Instalación

Requiere Windows 10 u 11 de 64 bits.

1. Descarga `Share-VPN-Setup-<version>.exe` desde [Releases](https://github.com/plaipa/windows-vpn-share/releases).
2. Ejecútalo y pulsa **Install**.

Para quitarla, usa *Configuración → Aplicaciones → Aplicaciones instaladas*.

### Si Windows bloquea el instalador o muestra un error

El instalador no está firmado digitalmente, así que Windows puede detenerlo. Los mensajes de Windows pueden aparecer en tu idioma.

| Qué ves | Qué hacer |
|---|---|
| **«Windows protected your PC»** (SmartScreen) | Pulsa **More info** y luego **Run anyway**. |
| **Smart App Control** lo bloqueó y no hay botón *Run anyway* | Mira [más abajo](#smart-app-control). |
| El navegador detiene la descarga | Abre la lista de descargas del navegador y elige conservar el archivo. |
| Windows pide permisos de administrador | Acepta. Sin una cuenta de administrador no se puede instalar. |
| **«Setup couldn't finish»** y un aviso de que Share VPN está abierta | Cierra Share VPN y vuelve a pulsar **Install**. |
| **«Setup couldn't finish»** con otro mensaje | Reinicia el PC e inténtalo de nuevo. Si se repite, [abre un issue](https://github.com/plaipa/windows-vpn-share/issues) con el texto exacto y tu versión de Windows. |

Continúa solo si descargaste el archivo desde la [página de Releases de este proyecto](https://github.com/plaipa/windows-vpn-share/releases). Para comprobarlo, ejecuta esto en PowerShell en la carpeta de descargas y compara el resultado con el SHA-256 de las notas de la versión:

```powershell
Get-FileHash .\Share-VPN-Setup-*.exe
```

#### Smart App Control

Esta protección de Windows 11 bloquea las apps sin firmar que no reconoce, y [Windows no permite excepciones para una sola app](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions). Puedes:

- **Dejarla activada** y usar Share VPN en otro PC, o esperar a una versión firmada. Es la opción más segura.
- **Desactivarla** en *Seguridad de Windows → Control de aplicaciones y navegador → Smart App Control*. Esto reduce la protección frente a todas las apps, no solo esta. Microsoft dice que las actualizaciones recientes permiten volver a activarla sin reinstalar Windows, así que actualiza Windows primero. Al reactivarla, Share VPN puede volver a bloquearse.

## Conviene saber

- **Una salida a la vez.** Windows comparte por un puerto LAN o por el punto de acceso, no por ambos.
- **El puerto por el que entra internet no puede ser la salida.** La excepción es el Wi-Fi, si la tarjeta puede crear un punto de acceso mientras está conectada.
- **No es un kill switch.** Si la VPN se cae, los dispositivos deberían quedarse sin internet, pero no se ha verificado en todos los casos. Con el punto de acceso también hay un breve instante entre su activación y la aplicación de la ruta de la VPN.
- **Después de reiniciar,** abre la app y pulsa Apply otra vez.
- **Sustituye a otros usos compartidos.** Windows solo permite una conexión compartida, así que Apply desactiva cualquier otra del PC.

### Si algo no funciona

- **WireGuard está conectado, pero los dispositivos no tienen internet:** edita el túnel y desactiva *Block untunneled traffic (kill-switch)*. También bloquea los dispositivos con los que compartes.
- **La PlayStation va lenta:** pon la MTU de la consola en 1280. Su tipo de NAT probablemente será *Strict* (tipo 3).
- **¿Sigues con problemas?** [Abre un issue](https://github.com/plaipa/windows-vpn-share/issues) con tu versión de Windows, el tipo de VPN y lo que muestra la app.

## Legal y privacidad

- La app no recopila datos ni incluye analíticas. Solo cambia la configuración de red de tu PC.
- El uso de una VPN o compartir una conexión puede estar restringido por la ley, por tu proveedor de VPN o por las normas de tu red. Cumplirlas es tu responsabilidad.
- PlayStation, Windows, WireGuard y OpenVPN son marcas de sus propietarios. Este proyecto no está afiliado a ellos.
- Licencia [MIT](../LICENSE), sin garantía.

Cómo funciona, cómo compilarla y la política de firma de código están en el [README en inglés](../README.md#how-it-works), que es la versión de referencia.
