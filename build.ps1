# Builds ShareVPN.exe and the installer Share-VPN-Setup-<version>.exe into dist\.
# Uses only the C# compiler that ships with Windows 10/11 (.NET Framework 4.8): nothing to install.
#   powershell -ExecutionPolicy Bypass -File build.ps1
#   ... -Test    builds into dist-test\ without the administrator prompt, for trying the window and the installer
#   ... -Thumbprint <id>   signs both files with a code signing certificate from the Windows certificate store
param([switch]$Test, [string]$Thumbprint, [string]$TimestampServer = 'http://time.certum.pl')
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$version = (Get-Content (Join-Path $root 'VERSION') -TotalCount 1).Trim()
$src = Join-Path $root 'src'
$assets = Join-Path $root 'assets'
$out = Join-Path $root $(if ($Test) { 'dist-test' } else { 'dist' })
New-Item -ItemType Directory -Force $out | Out-Null
# The compiler can't handle long paths, so it works in a short temporary folder.
$work = Join-Path $env:TEMP ('svpn-' + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $work | Out-Null

$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fx 'csc.exe'
$winmd = Join-Path $env:WINDIR 'System32\WinMetadata'

$manifest = Join-Path $work 'app.manifest'
$text = [IO.File]::ReadAllText((Join-Path $src 'app.manifest'))
if ($Test) { $text = $text.Replace('requireAdministrator', 'asInvoker') }
[IO.File]::WriteAllText($manifest, $text)
$versionFile = Join-Path $work 'Version.cs'
[IO.File]::WriteAllText($versionFile, "[assembly: System.Reflection.AssemblyVersion(""$version.0"")]")

$common = @('/nologo', '/optimize+', '/target:winexe', '/platform:anycpu', '/codepage:65001', '/warn:4', '/warnaserror+',
    "/win32manifest:$manifest", "/win32icon:$(Join-Path $assets 'AppIcon.ico')",
    "/resource:$(Join-Path $assets 'icon.png'),icon.png",
    "/lib:$fx,$(Join-Path $fx 'WPF')", '/r:System.dll', '/r:System.Core.dll', '/r:System.Xaml.dll',
    '/r:WindowsBase.dll', '/r:PresentationCore.dll', '/r:PresentationFramework.dll')

$app = Join-Path $work 'ShareVPN.exe'
& $csc $common "/out:$app" "/resource:$(Join-Path $src 'MainWindow.xaml'),MainWindow.xaml" `
    '/r:System.Management.dll' '/r:System.ServiceProcess.dll' '/r:System.Runtime.dll' '/r:System.Threading.Tasks.dll' `
    '/r:System.Runtime.InteropServices.WindowsRuntime.dll' `
    "/r:$(Join-Path $winmd 'Windows.Foundation.winmd')" "/r:$(Join-Path $winmd 'Windows.Networking.winmd')" `
    (Join-Path $src 'App.cs') (Join-Path $src 'Engine.cs') (Join-Path $src 'Strings.cs') $versionFile
if ($LASTEXITCODE -ne 0) { throw 'ShareVPN.exe did not compile' }

function Add-Signature($file) {
    if (-not $Thumbprint) { return }
    $cert = Get-ChildItem Cert:\CurrentUser\My, Cert:\LocalMachine\My -CodeSigningCert | Where-Object { $_.Thumbprint -eq $Thumbprint } | Select-Object -First 1
    if (-not $cert) { throw "No code signing certificate with thumbprint $Thumbprint" }
    # The timestamp keeps the signature valid after the certificate expires.
    $s = Set-AuthenticodeSignature -FilePath $file -Certificate $cert -HashAlgorithm SHA256 -IncludeChain All -TimestampServer $TimestampServer
    if ($s.Status -ne 'Valid') { throw "Signing $(Split-Path -Leaf $file) failed: $($s.StatusMessage)" }
}

# The app is signed before it goes into the installer, so the installed copy is signed too.
Add-Signature $app

$setup = Join-Path $work "Share-VPN-Setup-$version.exe"
$define = if ($Test) { '/define:TESTBUILD' } else { '/define:RELEASE' }
& $csc $common $define "/out:$setup" "/resource:$app,ShareVPN.exe" (Join-Path $src 'Setup.cs') (Join-Path $src 'Strings.cs') $versionFile
if ($LASTEXITCODE -ne 0) { throw 'The installer did not compile' }
Add-Signature $setup

Copy-Item $app, $setup $out -Force
Get-FileHash -Algorithm SHA256 $setup, $app | ForEach-Object { "$($_.Hash.ToLower())  $(Split-Path -Leaf $_.Path)" }
Remove-Item $work -Recurse -Force
