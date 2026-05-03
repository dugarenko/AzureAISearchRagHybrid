#Requires -Version 5.1
<#
.SYNOPSIS
    Ustawia certyfikat deweloperski HTTPS ASP.NET Core jako zaufany.

.DESCRIPTION
    ASP.NET Core generuje wlasny (self-signed) certyfikat TLS do uzytku lokalnego.
    Przeglądarki domyslnie mu nie ufaja (ERR_CERT_AUTHORITY_INVALID / NET::ERR_CERT_AUTHORITY_INVALID).
    Skrypt dodaje ten certyfikat do magazynu zaufanych certyfikatow systemu Windows
    (Trusted Root Certification Authorities), dzieki czemu Chrome, Edge i inne przegladarki
    uzywajace Windows Certificate Store przestaja wyswietlac ostrzezenie.

.NOTES
    - Wymagane: .NET SDK zainstalowane w systemie
    - Firefox ma wlasny magazyn certyfikatow – moze wymagac oddzielnej konfiguracji
    - Uruchom ponownie przeglądarke po wykonaniu skryptu
    - Jednorazowe – nie trzeba powtarzac po kazdym `dotnet run`
#>

Write-Host ""
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "  Zaufanie certyfikatowi deweloperski HTTPS ASP.NET Core  " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

# Sprawdź czy dotnet jest zainstalowany
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host "[BLAD] Nie znaleziono polecenia 'dotnet'." -ForegroundColor Red
    Write-Host "       Zainstaluj .NET SDK ze strony: https://dotnet.microsoft.com/download" -ForegroundColor Red
    exit 1
}

$dotnetVersion = dotnet --version
Write-Host "[INFO] Znaleziono .NET SDK: $dotnetVersion" -ForegroundColor Gray

# Sprawdź aktualny stan certyfikatu
Write-Host "[INFO] Sprawdzanie stanu certyfikatu..." -ForegroundColor Gray
$checkOutput = dotnet dev-certs https --check 2>&1
$isTrusted = $checkOutput -match "trusted"

if ($isTrusted) {
    Write-Host ""
    Write-Host "[OK] Certyfikat jest juz zaufany — nie trzeba nic robic." -ForegroundColor Green
    Write-Host ""
    Write-Host "Jesli mimo to widzisz blad certyfikatu w przegladarce:" -ForegroundColor Yellow
    Write-Host "  1. Zamknij calkowicie przegladarke (wszystkie okna)" -ForegroundColor Yellow
    Write-Host "  2. Otworz ponownie i odwiedz: https://localhost:7001" -ForegroundColor Yellow
    exit 0
}

# Zaufaj certyfikatowi
Write-Host "[INFO] Dodawanie certyfikatu do zaufanych..." -ForegroundColor Gray
Write-Host "       Jesli pojawi sie okno dialogowe systemu Windows, kliknij 'Tak'." -ForegroundColor Yellow
Write-Host ""

dotnet dev-certs https --trust

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "[OK] Certyfikat zostal dodany do zaufanych." -ForegroundColor Green
    Write-Host ""
    Write-Host "Co teraz:" -ForegroundColor Cyan
    Write-Host "  1. Zamknij CALKOWICIE przegladarke (wszystkie okna, nie tylko zakladki)" -ForegroundColor White
    Write-Host "  2. Otworz przegladarke ponownie" -ForegroundColor White
    Write-Host "  3. Odwiedz raz: https://localhost:7001  (powinno zaladowac sie bez ostrzezenia)" -ForegroundColor White
    Write-Host "  4. Mozesz juz logowac sie w aplikacji:" -ForegroundColor White
    Write-Host "       Client (panel uzytkownika) : http://localhost:4201" -ForegroundColor White
    Write-Host "       Admin (panel admina)       : http://localhost:4202" -ForegroundColor White
    Write-Host ""
    Write-Host "[UWAGA] Firefox uzywa wlasnego magazynu certyfikatow." -ForegroundColor Yellow
    Write-Host "        W Firefox odwiedz https://localhost:7001 i zaakceptuj wyjatek recznie." -ForegroundColor Yellow
} else {
    Write-Host ""
    Write-Host "[BLAD] Nie udalo sie dodac certyfikatu." -ForegroundColor Red
    Write-Host "       Sprobuj uruchomic skrypt jako Administrator:" -ForegroundColor Red
    Write-Host "       Prawy przycisk na PowerShell -> 'Uruchom jako administrator'" -ForegroundColor Red
    exit 1
}
