<p align="center"><img src="banner-en.png" alt="Share VPN pour Windows : connectez votre VPN une fois sur le PC, puis partagez-le avec une console, un téléphone ou un portable, par câble LAN ou point d’accès Wi-Fi"></p>

<h1 align="center">Share VPN pour Windows</h1>

<p align="center">
  <a href="https://github.com/plaipa/windows-vpn-share/releases"><b>⬇ Télécharger pour Windows 10/11</b></a> ·
  <a href="https://github.com/plaipa/mac-vpn-share">Version macOS</a>
</p>

<p align="center">
  <a href="../README.md">English</a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.ar.md">العربية</a> ·
  <b>Français</b> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.fa.md">فارسی</a>
</p>

Les consoles et de nombreux téléviseurs ne peuvent pas exécuter d’application VPN. Share VPN leur permet d’utiliser celui de votre PC : connectez le VPN dans Windows, choisissez un **port LAN** ou le **point d’accès Wi-Fi**, puis cliquez sur **Apply**. Rien à installer sur l’autre appareil.

L’application est en anglais et en persan. Ce guide garde les noms des boutons en anglais.

> La fenêtre, la détection du VPN et l’installateur ont été essayés, mais le partage d’un vrai VPN avec de vrais appareils n’a pas encore été confirmé. Si vous l’essayez, [dites-nous ce qui a marché ou non](https://github.com/plaipa/windows-vpn-share/issues).

## À quoi ça sert

| Votre PC reçoit Internet par | Partagez le VPN par | Par exemple |
|---|---|---|
| Wi-Fi | Port LAN | Une PlayStation branchée par câble |
| Câble LAN | Point d’accès Wi-Fi | Téléphones, tablettes et portables |
| Wi-Fi | Point d’accès Wi-Fi | La même chose, si votre carte Wi-Fi peut faire les deux à la fois |

- **Trouve le VPN pour vous.** Vous pouvez aussi choisir l’adaptateur vous-même ou partager la connexion directe.
- **Configure le point d’accès,** y compris son nom et son mot de passe.
- **Réapplique le partage** quand le VPN se reconnecte, tant que l’application est ouverte.
- **Évite une erreur courante :** si aucun VPN n’est connecté, Apply ne change rien.
- **Gratuit et open source,** sans publicité ni pistage.

## Premiers pas

1. **Connectez votre VPN** sur le PC.
2. Ouvrez **Share VPN**. Windows demande les droits d’administrateur, nécessaires pour partager une connexion.
3. Sous **Connection to share**, gardez *VPN (auto-detect)* ou choisissez l’adaptateur.
4. Sous **Share it with**, choisissez le point d’accès Wi-Fi ou un port LAN.
5. Cliquez sur **Apply**, puis connectez l’appareil. Par câble LAN, laissez son réseau en automatique (DHCP).

Pour revenir à la normale, cliquez sur **Stop sharing**.

<p align="center"><img src="screenshot-en.png" width="420" alt="Share VPN"></p>

## Quels VPN fonctionnent ?

Share VPN partage un VPN **déjà connecté** ; il ne le connecte pas à votre place. Il est conçu pour tout VPN qui crée une carte réseau :

| VPN | Comment le connecter |
|---|---|
| IKEv2, L2TP, SSTP, PPTP | Paramètres Windows → Réseau et Internet → VPN |
| WireGuard | Application WireGuard |
| OpenVPN | Application OpenVPN |
| Applications de type V2Ray | Uniquement en mode TUN, pas en mode proxy |

## Installation

Nécessite Windows 10 ou 11 en 64 bits.

1. Téléchargez `Share-VPN-Setup-<version>.exe` depuis [Releases](https://github.com/plaipa/windows-vpn-share/releases).
2. Lancez-le et cliquez sur **Install**.

Pour la supprimer : *Paramètres → Applications → Applications installées*.

### Si Windows bloque l’installateur ou affiche une erreur

L’installateur n’est pas signé numériquement, Windows peut donc l’arrêter. Les messages de Windows peuvent s’afficher dans votre langue.

| Ce que vous voyez | Que faire |
|---|---|
| **« Windows protected your PC »** (SmartScreen) | Cliquez sur **More info**, puis **Run anyway**. |
| **Smart App Control** l’a bloqué, sans bouton *Run anyway* | Voir [plus bas](#smart-app-control). |
| Le navigateur arrête le téléchargement | Ouvrez la liste des téléchargements du navigateur et choisissez de conserver le fichier. |
| Windows demande les droits d’administrateur | Acceptez. Sans compte administrateur, l’installation est impossible. |
| **« Setup couldn't finish »** et un message indiquant que Share VPN est ouvert | Fermez Share VPN et cliquez de nouveau sur **Install**. |
| **« Setup couldn't finish »** avec un autre message | Redémarrez le PC et réessayez. Si l’erreur revient, [ouvrez un ticket](https://github.com/plaipa/windows-vpn-share/issues) avec le texte exact et votre version de Windows. |

Ne continuez que si le fichier vient de la [page Releases de ce projet](https://github.com/plaipa/windows-vpn-share/releases). Pour le vérifier, exécutez ceci dans PowerShell, dans le dossier de téléchargement, et comparez le résultat au SHA-256 des notes de version :

```powershell
Get-FileHash .\Share-VPN-Setup-*.exe
```

#### Smart App Control

Cette protection de Windows 11 bloque les applications non signées qu’elle ne reconnaît pas, et [Windows ne permet pas d’exception pour une seule application](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions). Vous pouvez :

- **La laisser activée** et utiliser Share VPN sur un autre PC, ou attendre une version signée. C’est le choix le plus sûr.
- **La désactiver** dans *Sécurité Windows → Contrôle des applications et du navigateur → Smart App Control*. Cela réduit la protection contre toutes les applications, pas seulement celle-ci. Microsoft indique que les mises à jour récentes permettent de la réactiver sans réinstaller Windows ; mettez donc Windows à jour d’abord. Une fois réactivée, elle peut bloquer de nouveau Share VPN.

## Bon à savoir

- **Une seule sortie à la fois.** Windows partage par un port LAN ou par le point d’accès, pas les deux.
- **Le port par lequel arrive Internet ne peut pas être la sortie.** Le Wi-Fi fait exception si la carte peut créer un point d’accès tout en restant connectée.
- **Ce n’est pas un kill switch.** Si le VPN tombe, les appareils devraient perdre Internet, mais ce n’est pas vérifié dans tous les cas. Avec le point d’accès, il y a aussi un court instant entre son démarrage et l’application de la route VPN.
- **Après un redémarrage,** ouvrez l’application et cliquez de nouveau sur Apply.
- **Les autres partages sont remplacés.** Windows n’autorise qu’une connexion partagée : Apply désactive donc tout autre partage sur le PC.

### Si quelque chose ne marche pas

- **WireGuard est connecté, mais les appareils n’ont pas Internet :** modifiez le tunnel et désactivez *Block untunneled traffic (kill-switch)*. Cette option bloque aussi les appareils avec lesquels vous partagez.
- **La PlayStation est lente :** réglez la MTU de la console sur 1280. Son type de NAT sera probablement *Strict* (type 3).
- **Toujours bloqué ?** [Ouvrez un ticket](https://github.com/plaipa/windows-vpn-share/issues) avec votre version de Windows, le type de VPN et ce qu’affiche l’application.

## Mentions légales et confidentialité

- L’application ne collecte aucune donnée et n’a pas d’outil d’analyse. Elle modifie seulement les paramètres réseau de votre PC.
- L’usage d’un VPN ou le partage d’une connexion peut être limité par la loi, votre fournisseur de VPN ou les règles de votre réseau. Vous êtes responsable de leur respect.
- PlayStation, Windows, WireGuard et OpenVPN sont des marques de leurs propriétaires. Ce projet n’y est pas affilié.
- Licence [MIT](../LICENSE), sans garantie.

Le fonctionnement, la compilation et la politique de signature du code sont décrits dans le [README en anglais](../README.md#how-it-works), qui fait référence.
