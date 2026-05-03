#Requires -RunAsAdministrator
<#
.SYNOPSIS
    Ustawia zmienne srodowiskowe systemu Windows dla aplikacji AzureAISearchRagHybrid.Api.

.DESCRIPTION
    Zapisuje sekrety jako zmienne srodowiskowe na poziomie maszyny (Machine scope)
    z prefiksem RAGAPP_. ASP.NET Core wczytuje tylko zmienne z tym prefiksem
    i automatycznie go obcina przy mapowaniu na klucze konfiguracji:

        RAGAPP_ConnectionStrings__Default  ->  ConnectionStrings:Default
        RAGAPP_AzureOpenAI__ApiKey         ->  AzureOpenAI:ApiKey

    Prefiks izoluje zmienne tego projektu od innych aplikacji na tej samej maszynie.
    Zmienne sa przechowywane w rejestrze Windows (HKLM) - poza projektem, nie trafia do repo.
    Dzialaja niezaleznie od sposobu uruchomienia: dotnet run, IIS Local, IIS produkcyjny.

    UWAGA: W nazwach zmiennych uzywaj podwojnego podkreslnika (__) jako separatora
    hierarchii - systemowe zmienne Windows nie obsluguja dwukropka (:) w nazwie.

.EXAMPLE
    .\set-windows-env-vars.ps1
#>

# Wartosci sekretow - uzupelnij przed uruchomieniem
$envVars = [ordered]@{
    "RAGAPP_ConnectionStrings__Default"  = "Server=localhost;Database=AzureAISearchRagHybrid;Trusted_Connection=True;TrustServerCertificate=True;"
    "RAGAPP_AzureAISearch__Endpoint"     = "https://<twoja-usluga>.search.windows.net"
    "RAGAPP_AzureAISearch__ApiKey"       = "<twoj-klucz>"
    "RAGAPP_AzureOpenAI__Endpoint"       = "https://<twoja-usluga>.openai.azure.com"
    "RAGAPP_AzureOpenAI__ApiKey"         = "<twoj-klucz>"
    "RAGAPP_Authentication__Jwt__Secret" = "<wygenerowany-sekret>"
}

# -------------------------------------------------------------------------

foreach ($key in $envVars.Keys) {
    $value = $envVars[$key]

    if ([string]::IsNullOrWhiteSpace($value)) {
        Write-Warning "Pomijam '$key' - wartosc jest pusta. Uzupelnij zmienna w skrypcie."
        continue
    }

    $existing = [System.Environment]::GetEnvironmentVariable($key, "Machine")
    [System.Environment]::SetEnvironmentVariable($key, $value, "Machine")

    if ($null -ne $existing) {
        Write-Host "  [zaktualizowano] $key" -ForegroundColor Yellow
    } else {
        Write-Host "  [dodano] $key" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Gotowe. Uruchom ponownie Visual Studio / IIS aby zmiany weszly w zycie." -ForegroundColor Cyan
