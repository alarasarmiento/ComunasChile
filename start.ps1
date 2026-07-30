# =============================================================================
# start.ps1 - Levanta API y Web en ventanas separadas y espera a que el API
#              este realmente escuchando antes de arrancar el Web.
# Uso:      pwsh -File start.ps1     (o)     powershell -File start.ps1
# =============================================================================

$ErrorActionPreference = 'Stop'

$repoRoot = $PSScriptRoot
$apiPath  = Join-Path $repoRoot 'src\ComunasChile.Api'
$webPath  = Join-Path $repoRoot 'src\ComunasChile.Web'
$apiUrl   = 'http://localhost:5080/health'

if (-not (Test-Path $apiPath)) { throw "No se encontro $apiPath" }
if (-not (Test-Path $webPath)) { throw "No se encontro $webPath" }

Write-Host ''
Write-Host '=== Comunas de Chile ===' -ForegroundColor Cyan
Write-Host ''
Write-Host '1) Levantando ComunasChile.Api en ventana nueva...' -ForegroundColor Yellow
Start-Process -FilePath 'powershell' -ArgumentList @(
    '-NoExit', '-Command',
    "Set-Location '$apiPath'; Write-Host '>> API: http://localhost:5080  (Swagger: /swagger)' -ForegroundColor Green; dotnet run --launch-profile http"
) | Out-Null

Write-Host '2) Esperando a que el API responda en /health...' -ForegroundColor Yellow
$maxIntentos = 60
$intento = 0
$apiListo = $false

while ($intento -lt $maxIntentos -and -not $apiListo) {
    Start-Sleep -Milliseconds 1000
    $intento++
    try {
        $resp = Invoke-WebRequest -Uri $apiUrl -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
        if ($resp.StatusCode -eq 200) { $apiListo = $true }
    } catch {
        Write-Host "   intento $intento/$maxIntentos ..." -ForegroundColor DarkGray
    }
}

if (-not $apiListo) {
    Write-Host ''
    Write-Host 'ERROR: el API no respondio en 60 segundos. Revisa la ventana del API.' -ForegroundColor Red
    exit 1
}

Write-Host '   API listo!' -ForegroundColor Green
Write-Host ''
Write-Host '3) Levantando ComunasChile.Web en ventana nueva...' -ForegroundColor Yellow
Start-Process -FilePath 'powershell' -ArgumentList @(
    '-NoExit', '-Command',
    "Set-Location '$webPath'; Write-Host '>> Web: http://localhost:5090' -ForegroundColor Green; dotnet run --launch-profile http"
) | Out-Null

Write-Host ''
Write-Host 'Listo. En unos segundos podras abrir:' -ForegroundColor Cyan
Write-Host '   Web    -> http://localhost:5090' -ForegroundColor White
Write-Host '   API    -> http://localhost:5080/swagger' -ForegroundColor White
Write-Host ''
Write-Host 'Credenciales: admin / Admin.2026' -ForegroundColor Gray
Write-Host ''
