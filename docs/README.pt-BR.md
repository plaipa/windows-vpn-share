<p align="center"><img src="banner-en.png" alt="Share VPN para Windows: conecte sua VPN uma vez no PC e compartilhe com um console, celular ou notebook, por cabo LAN ou ponto de acesso Wi-Fi"></p>

<h1 align="center">Share VPN para Windows</h1>

<p align="center">
  <a href="https://github.com/plaipa/windows-vpn-share/releases"><b>⬇ Baixar para Windows 10/11</b></a> ·
  <a href="https://github.com/plaipa/mac-vpn-share">Versão para macOS</a>
</p>

<p align="center">
  <a href="../README.md">English</a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.fr.md">Français</a> ·
  <b>Português</b> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.fa.md">فارسی</a>
</p>

Consoles e muitas TVs não conseguem rodar um app de VPN. O Share VPN permite que eles usem a do seu PC: conecte a VPN no Windows, escolha uma **porta LAN** ou o **ponto de acesso Wi-Fi** e clique em **Apply**. Não é preciso instalar nada no outro aparelho.

O aplicativo está em inglês e persa. Este guia mantém os nomes dos botões em inglês.

> A janela, a detecção da VPN e o instalador foram testados, mas o compartilhamento de uma VPN real com aparelhos reais ainda não foi confirmado. Se você testar, [conte o que funcionou e o que não funcionou](https://github.com/plaipa/windows-vpn-share/issues).

## Para que serve

| Seu PC recebe internet por | Compartilhe a VPN por | Por exemplo |
|---|---|---|
| Wi-Fi | Porta LAN | Um PlayStation conectado por cabo |
| Cabo LAN | Ponto de acesso Wi-Fi | Celulares, tablets e notebooks |
| Wi-Fi | Ponto de acesso Wi-Fi | O mesmo, se sua placa Wi-Fi fizer as duas coisas ao mesmo tempo |

- **Encontra a VPN para você.** Também é possível escolher o adaptador ou compartilhar a conexão direta.
- **Configura o ponto de acesso,** incluindo nome e senha.
- **Aplica o compartilhamento de novo** quando a VPN reconecta, enquanto o app estiver aberto.
- **Evita um erro comum:** se nenhuma VPN estiver conectada, Apply não muda nada.
- **Grátis e de código aberto,** sem anúncios nem rastreamento.

## Como começar

1. **Conecte sua VPN** no PC.
2. Abra o **Share VPN**. O Windows pede permissão de administrador, necessária para compartilhar uma conexão.
3. Em **Connection to share**, mantenha *VPN (auto-detect)* ou escolha o adaptador.
4. Em **Share it with**, escolha o ponto de acesso Wi-Fi ou uma porta LAN.
5. Clique em **Apply** e conecte o aparelho. No cabo LAN, deixe a rede dele no automático (DHCP).

Para voltar ao normal, clique em **Stop sharing**.

<p align="center"><img src="screenshot-en.png" width="420" alt="Share VPN"></p>

## Quais VPNs funcionam?

O Share VPN compartilha uma VPN que **já está conectada**; ele não conecta a VPN por você. Foi feito para qualquer VPN que crie um adaptador de rede:

| VPN | Como conectar |
|---|---|
| IKEv2, L2TP, SSTP, PPTP | Configurações do Windows → Rede e Internet → VPN |
| WireGuard | App WireGuard |
| OpenVPN | App OpenVPN |
| Apps do tipo V2Ray | Somente no modo TUN, não no modo proxy |

## Instalação

Requer Windows 10 ou 11 de 64 bits.

1. Baixe `Share-VPN-Setup-<version>.exe` em [Releases](https://github.com/plaipa/windows-vpn-share/releases).
2. Execute e clique em **Install**.

Para remover, use *Configurações → Aplicativos → Aplicativos instalados*.

### Se o Windows bloquear o instalador ou mostrar um erro

O instalador não tem assinatura digital, então o Windows pode impedi-lo. As mensagens do Windows podem aparecer no seu idioma.

| O que aparece | O que fazer |
|---|---|
| **"Windows protected your PC"** (SmartScreen) | Clique em **More info** e depois em **Run anyway**. |
| O **Smart App Control** bloqueou e não há botão *Run anyway* | Veja [abaixo](#smart-app-control). |
| O navegador interrompe o download | Abra a lista de downloads do navegador e escolha manter o arquivo. |
| O Windows pede permissão de administrador | Aceite. Sem uma conta de administrador não é possível instalar. |
| **"Setup couldn't finish"** e um aviso de que o Share VPN está aberto | Feche o Share VPN e clique em **Install** de novo. |
| **"Setup couldn't finish"** com outra mensagem | Reinicie o PC e tente de novo. Se repetir, [abra uma issue](https://github.com/plaipa/windows-vpn-share/issues) com o texto exato e sua versão do Windows. |

Só continue se você baixou o arquivo da [página de Releases deste projeto](https://github.com/plaipa/windows-vpn-share/releases). Para conferir, execute isto no PowerShell, na pasta de downloads, e compare o resultado com o SHA-256 das notas da versão:

```powershell
Get-FileHash .\Share-VPN-Setup-*.exe
```

#### Smart App Control

Esta proteção do Windows 11 bloqueia apps sem assinatura que ela não reconhece, e [o Windows não permite exceção para um único app](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions). Você pode:

- **Deixá-la ligada** e usar o Share VPN em outro PC, ou esperar uma versão assinada. É a opção mais segura.
- **Desligá-la** em *Segurança do Windows → Controle de aplicativos e do navegador → Smart App Control*. Isso reduz a proteção contra todos os apps, não só este. A Microsoft diz que atualizações recentes permitem religá-la sem reinstalar o Windows, então atualize o Windows antes. Depois de religada, ela pode bloquear o Share VPN novamente.

## Bom saber

- **Uma saída por vez.** O Windows compartilha por uma porta LAN ou pelo ponto de acesso, não pelos dois.
- **A porta por onde a internet entra não pode ser a saída.** O Wi-Fi é a exceção, se a placa conseguir criar um ponto de acesso enquanto está conectada.
- **Não é um kill switch.** Se a VPN cair, os aparelhos devem ficar sem internet, mas isso não foi verificado em todas as situações. Com o ponto de acesso, também há um breve momento entre ele ligar e a rota da VPN ser aplicada.
- **Depois de reiniciar,** abra o app e clique em Apply de novo.
- **Outros compartilhamentos são substituídos.** O Windows permite só uma conexão compartilhada, então Apply desliga qualquer outra no PC.

### Se algo não funcionar

- **O WireGuard está conectado, mas os aparelhos ficam sem internet:** edite o túnel e desligue *Block untunneled traffic (kill-switch)*. Essa opção também bloqueia os aparelhos com quem você compartilha.
- **O PlayStation está lento:** defina a MTU do console como 1280. O tipo de NAT provavelmente será *Strict* (tipo 3).
- **Ainda com problemas?** [Abra uma issue](https://github.com/plaipa/windows-vpn-share/issues) com sua versão do Windows, o tipo de VPN e o que o app mostra.

## Aviso legal e privacidade

- O app não coleta dados nem tem analytics. Ele só muda as configurações de rede do seu PC.
- O uso de VPN ou o compartilhamento de conexão pode ser restrito por lei, pelo seu provedor de VPN ou pelas regras da sua rede. Cumpri-las é responsabilidade sua.
- PlayStation, Windows, WireGuard e OpenVPN são marcas de seus donos. Este projeto não é afiliado a eles.
- Licença [MIT](../LICENSE), sem garantia.

Como funciona, como compilar e a política de assinatura de código estão no [README em inglês](../README.md#how-it-works), que é a versão de referência.
