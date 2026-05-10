<#
PowerShell script to quickly start IIS Express hosting the Website folder and test personnel.aspx availability.
Usage examples:
  .\test_personnel.ps1                # start IIS Express on default port 8085 and open BackOffice URL
  .\test_personnel.ps1 -Port 8086 -OpenBrowser:$false -KeepRunning:$false

This script does NOT automate form submission (WebForms viewstate and file upload make that brittle). It:
 - launches IIS Express pointing at the Website project folder
 - waits for the server to be reachable
 - GETs the personnel pages for BackOffice and FrontOffice and reports HTTP status
 - optionally opens the pages in the default browser

Adjust $DefaultSitePath if your workspace is in a different location.
#>
param(
    [int]$Port = 8085,
    [string]$SitePath = "C:\Users\PC\source\repos\WebsiteRefeades\Website",
    [string]$BackOfficePath = "/files/personnel.aspx",
    [string]$FrontOfficePath = "/personnel.aspx",
    [switch]$OpenBrowser = $true,
    [switch]$KeepRunning = $true
)

function Get-IISExpressExe {
    $possible = @(
        "$env:ProgramFiles\IIS Express\iisexpress.exe",
        "$env:ProgramFiles(x86)\IIS Express\iisexpress.exe"
    )
    foreach ($p in $possible) {
        if (Test-Path $p) { return $p }
    }
    return $null
}

$iis = Get-IISExpressExe
if (-not $iis) {
    Write-Error "IIS Express not found. Install IIS Express or provide another host."
    exit 1
}

if (-not (Test-Path $SitePath)) {
    Write-Error "Site path not found: $SitePath"
    exit 1
}

$baseUrl = "http://localhost:$Port"
$boUrl = "$baseUrl$BackOfficePath"
$foUrl = "$baseUrl$FrontOfficePath"

Write-Host "Starting IIS Express hosting path: $SitePath on port $Port..."

# Start IIS Express
$startInfo = @($iis, "/path:$SitePath", "/port:$Port")
$proc = Start-Process -FilePath $iis -ArgumentList "/path:$SitePath","/port:$Port" -PassThru -WindowStyle Hidden

# Wait until the port is open (timeout 20s)
$timeout = 20
$ok = $false
for ($i=0; $i -lt $timeout; $i++) {
    try {
        $r = Invoke-WebRequest -Uri $baseUrl -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
        $ok = $true; break
    } catch {
        Start-Sleep -Seconds 1
    }
}

if (-not $ok) {
    Write-Error "IIS Express did not become available on $baseUrl within $timeout seconds. Check logs."
    if ($proc -and !$KeepRunning) { $proc | Stop-Process -Force }
    exit 1
}

Write-Host "Server is up. Testing personnel pages..."

$results = @{}
$map = @{ "BackOffice" = $boUrl; "FrontOffice" = $foUrl }
foreach ($name in $map.Keys) {
    $url = $map[$name]
    try {
        $resp = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 10 -ErrorAction Stop
        $results[$name] = @{ Status = $resp.StatusCode; Length = $resp.Content.Length }
        Write-Host "$name => $url => HTTP $($resp.StatusCode) (content length: $($resp.Content.Length))"
    } catch {
        $err = $_.Exception.Message
        Write-Warning "$name => $url => Error: $err"
        $results[$name] = @{ Status = 'Error'; Message = $err }
    }
}

if ($OpenBrowser) {
    Write-Host "Opening pages in default browser..."
    try {
        Start-Process $boUrl
        Start-Sleep -Milliseconds 500
        Start-Process $foUrl
    } catch {
        Write-Warning "Unable to open default browser: $($_.Exception.Message)"
    }
}

Write-Host "Tests complete."
if (-not $KeepRunning) {
    Write-Host "Stopping IIS Express..."
    try { $proc | Stop-Process -Force -ErrorAction SilentlyContinue } catch {}
} else {
    Write-Host "IIS Express left running (process id: $($proc.Id)). To stop it run: Stop-Process -Id $($proc.Id)"
}

# Return results object
return $results
