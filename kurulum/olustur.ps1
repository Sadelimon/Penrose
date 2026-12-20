# PenroseKurulum.exe üretir. Ek araç gerekmez: .NET SDK ve Windows'taki csc.exe yeterli.
# Dikkat: appsettings.json (API anahtarları) kurulumun içine girer; dosyayı herkese açık yere koyma.
param([string]$Cikti = "$PSScriptRoot\..\publish")
$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot
$prj = "$kok\src\Penrose.WinForms"
$ara = Join-Path $Cikti 'uygulama'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force $ara | Out-Null

# exe, .NET'i kendi yanındaki "dotnet" klasöründe arar; kurulacak bilgisayarda .NET olması gerekmez.
dotnet publish $prj -c Release -p:DebugType=none -p:AppHostDotNetSearch=AppRelative -p:AppHostRelativeDotNet=dotnet -o $ara -v q -nologo | Where-Object { $_ -match ' error |Hata' }
if ($LASTEXITCODE) { throw 'Yayınlama başarısız' }
$surum = (Get-Content "$ara\Penrose.runtimeconfig.json" -Raw | ConvertFrom-Json).runtimeOptions.frameworks[0].version -replace '\.\d+$'
$kaynak = "$env:ProgramFiles\dotnet"
# hostfxr eski sürümleri de başlatır, en yenisi alınır; çalışma ortamı uygulamanın sürümüyle aynı olmalı.
$son = { param($k) Get-ChildItem $k -Directory | Where-Object { $_.Name -like "$surum.*" -or $k -like '*fxr' } | Sort-Object { [version]$_.Name } | Select-Object -Last 1 }
foreach ($k in 'host\fxr', 'shared\Microsoft.NETCore.App', 'shared\Microsoft.WindowsDesktop.App') {
    $s = & $son "$kaynak\$k"
    if (-not $s) { throw ".NET $surum bulunamadı: $k" }
    robocopy $s.FullName "$ara\dotnet\$k\$($s.Name)" /E /NFL /NDL /NJH /NJS /NP | Out-Null
}
if (-not (Test-Path "$ara\appsettings.json")) { throw 'appsettings.json yok; program anahtarsız çalışmaz.' }

& $csc /nologo /target:winexe /platform:anycpu "/out:$ara\Kaldir.exe" "/win32icon:$prj\penrose.ico" /r:Microsoft.CSharp.dll /r:System.Core.dll "$PSScriptRoot\Kaldir.cs"
if ($LASTEXITCODE) { throw 'Kaldırıcı derlenemedi' }

$zip = Join-Path $Cikti 'penrose.zip'
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($ara, $zip, 'Optimal', $false)

& $csc /nologo /target:winexe /platform:anycpu "/out:$Cikti\PenroseKurulum.exe" "/win32icon:$prj\penrose.ico" "/win32manifest:$PSScriptRoot\kurulum.manifest" `
    "/resource:$zip,penrose.zip" "/resource:$PSScriptRoot\logo.png,logo.png" /r:Microsoft.CSharp.dll /r:System.Core.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "$PSScriptRoot\Kurulum.cs"
if ($LASTEXITCODE) { throw 'Kurulum derlenemedi' }
"{0} ({1:N0} MB)" -f "$Cikti\PenroseKurulum.exe", ((Get-Item "$Cikti\PenroseKurulum.exe").Length / 1MB)
