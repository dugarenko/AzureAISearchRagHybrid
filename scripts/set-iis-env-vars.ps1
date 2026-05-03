#Requires -RunAsAdministrator
<#
.SYNOPSIS
    Dodaje zmienne srodowiskowe do konfiguracji aspNetCore w IIS dla wskazanej witryny.

.DESCRIPTION
    Zapisuje zmienne w sekcji system.webServer/aspNetCore/environmentVariables
    w pliku applicationHost.config (poziom maszyny, poza projektem, nie trafia do repo).

    Zmienne sa przekazywane bezposrednio do procesu aplikacji przez modul AspNetCore.
    Sa widoczne tylko dla wskazanej witryny IIS - nie koliduja z innymi aplikacjami.

.PARAMETER SiteName
    Nazwa witryny w IIS (widoczna w IIS Manager -> Sites). Domyslnie: "www.rag-space.app-api"

.EXAMPLE
    .\set-iis-env-vars.ps1
    .\set-iis-env-vars.ps1 -SiteName "MojaWitryna"
#>

param(
    [string]$SiteName = "www.rag-space.app-api"
)

# Wartosci sekretow - uzupelnij przed uruchomieniem
$envVars = [ordered]@{
    "ConnectionStrings:Default"  = "Server=localhost;Database=AzureAISearchRagHybrid;Trusted_Connection=True;TrustServerCertificate=True;"
    "AzureAISearch:Endpoint"     = "https://<twoja-usluga>.search.windows.net"
    "AzureAISearch:ApiKey"       = "<twoj-klucz>"
    "AzureOpenAI:Endpoint"       = "https://<twoja-usluga>.openai.azure.com"
    "AzureOpenAI:ApiKey"         = "<twoj-klucz>"
    "Authentication:Jwt:Secret"  = "<wygenerowany-sekret>"
}

# -------------------------------------------------------------------------

$mwaPath = "$env:SystemRoot\System32\inetsrv\Microsoft.Web.Administration.dll"
if (-not (Test-Path $mwaPath)) {
    Write-Error "Nie znaleziono Microsoft.Web.Administration.dll - upewnij sie ze IIS jest zainstalowany."
    exit 1
}
Add-Type -LiteralPath $mwaPath

$sm     = New-Object Microsoft.Web.Administration.ServerManager
$config = $sm.GetApplicationHostConfiguration()

$section = $config.GetSection("system.webServer/aspNetCore", $SiteName)
if ($null -eq $section) {
    Write-Error "Nie znaleziono sekcji aspNetCore dla witryny '$SiteName'. Sprawdz nazwe witryny."
    exit 1
}

$collection = $section.GetCollection("environmentVariables")

foreach ($key in $envVars.Keys) {
    $value = $envVars[$key]

    if ([string]::IsNullOrWhiteSpace($value)) {
        Write-Warning "Pomijam '$key' - wartosc jest pusta. Uzupelnij zmienna w skrypcie."
        continue
    }

    $existing = $collection | Where-Object { $_["name"] -eq $key } | Select-Object -First 1

    if ($null -ne $existing) {
        $existing["value"] = $value
        Write-Host "  [zaktualizowano] $key" -ForegroundColor Yellow
    } else {
        $newVar = $collection.CreateElement("environmentVariable")
        $newVar["name"]  = $key
        $newVar["value"] = $value
        $collection.Add($newVar)
        Write-Host "  [dodano] $key" -ForegroundColor Green
    }
}

$sm.CommitChanges()

Write-Host ""
Write-Host "Restartowanie puli aplikacji..." -ForegroundColor Cyan
Import-Module WebAdministration -ErrorAction Stop
$appPool = (Get-Item "IIS:\Sites\$SiteName").applicationPool
Restart-WebAppPool -Name $appPool
Write-Host "Gotowe. Pula $appPool zrestartowana." -ForegroundColor Cyan
