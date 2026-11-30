# Installs the Free Crosshair Game Bar widget.
#  1. Trusts this widget's certificate (Windows asks for admin permission once).
#  2. Installs the widget for the current user.


$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path

function Done($msg, $code) {
    Write-Host ""
    Write-Host $msg
    exit $code
}

try {
    $cer = Join-Path $here 'FreeCrosshair-widget.cer'
    $pkg = Get-ChildItem $here -File | Where-Object { $_.Extension -in '.msix', '.appx' } | Select-Object -First 1
    if (-not (Test-Path $cer) -or -not $pkg) {
        Done "Files are missing. Extract the whole zip first, then run Install-Widget.bat from the extracted folder." 1
    }

    # Step 1: trust the certificate the widget was signed with.
    $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2 $cer
    $trusted = Get-ChildItem Cert:\LocalMachine\TrustedPeople | Where-Object { $_.Thumbprint -eq $cert.Thumbprint }
    if (-not $trusted) {
        Write-Host "Step 1/2: trusting the widget's certificate."
        Write-Host "          Windows will ask for permission - click Yes."
        $cmd = "Import-Certificate -FilePath '" + $cer.Replace("'", "''") + "' -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null"
        $enc = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($cmd))
        $p = Start-Process powershell.exe -Verb RunAs -Wait -PassThru -WindowStyle Hidden `
            -ArgumentList "-NoProfile -ExecutionPolicy Bypass -EncodedCommand $enc"
        $trusted = Get-ChildItem Cert:\LocalMachine\TrustedPeople | Where-Object { $_.Thumbprint -eq $cert.Thumbprint }
        if (-not $trusted) { Done "The certificate wasn't trusted (permission was declined?). Run Install-Widget.bat again and click Yes." 1 }
    } else {
        Write-Host "Step 1/2: certificate already trusted."
    }

    # Step 2: install the widget (plus the Microsoft runtime packages it needs, if missing).
    Write-Host "Step 2/2: installing the widget..."
    $arch = if ($env:PROCESSOR_ARCHITECTURE -eq 'x86') { 'x86' } else { 'x64' }
    $depDir = Join-Path $here "Dependencies\$arch"
    $deps = @()
    if (Test-Path $depDir) { $deps = @(Get-ChildItem $depDir -File | Where-Object { $_.Extension -in '.appx', '.msix' } | ForEach-Object { $_.FullName }) }

    $installArgs = @{ Path = $pkg.FullName; ForceApplicationShutdown = $true; ForceUpdateFromAnyVersion = $true }
    if ($deps.Count -gt 0) { $installArgs.DependencyPath = $deps }
    Add-AppxPackage @installArgs

    Done "Installed! Start a game, press Win+G, open the widget menu and pick 'Free Crosshair'. Then click its pin icon." 0
}
catch {
    Done ("Install failed: " + $_.Exception.Message) 1
}
