# CLAUDE.md — AzureAISearchRagHybrid

## Język odpowiedzi

**Zawsze odpowiadaj po polsku** — niezależnie od języka pytania. Komentarze w kodzie, XML docs, komunikaty błędów w logice biznesowej — wszystko po polsku.

---

## Opis projektu

AzureAISearchRagHybrid to backend .NET 9 oparty na wzorcu **RAG (Retrieval-Augmented Generation)** z wykorzystaniem **Azure AI Search** oraz **Azure OpenAI**. Projekt stosuje **Vertical Slice Architecture** z MediatR, FluentValidation i Entity Framework Core.

## Struktura rozwiązania

```
backend/
  AzureAISearchRagHybrid.Api            # ASP.NET Core Web API – kontrolery, middleware, rejestracja DI
  AzureAISearchRagHybrid.Application    # Komendy/Zapytania MediatR, FluentValidation, DTO (Vertical Slice)
  AzureAISearchRagHybrid.Core           # Encje domenowe, interfejsy (repozytoria i serwisy), enumy, modele
  AzureAISearchRagHybrid.Infrastructure # EF Core, Azure AI Search, Azure OpenAI, e-mail, serwis tokenów
  AzureAISearchRagHybrid.Localization   # Zlokalizowane komunikaty błędów i UI (pliki .resx)
tests/
  AzureAISearchRagHybrid.Tests.Unit
  AzureAISearchRagHybrid.Tests.Integration
```

---

## Reguły architektury

### Vertical Slice (warstwa Application)
- Każda funkcja żyje we własnym folderze: `Application/<Domena>/<Commands|Queries>/<NazwaFunkcji>/`
- Zawsze twórz: `<Funkcja>Command.cs` (lub `Query`), `<Funkcja>CommandHandler.cs`, `<Funkcja>CommandValidator.cs` (jeśli potrzebny)
- Handler implementuje `IRequestHandler<TRequest, Result<TResponse>>`
- Zwracaj `Result<T>` lub `Result` — nigdy nie rzucaj wyjątków biznesowych z handlerów

### Warstwa Core
- Tylko interfejsy i encje domenowe — żadnego EF ani Azure SDK
- Interfejsy repozytoriów: `Core/Interfaces/Repositories/`
- Interfejsy serwisów: `Core/Interfaces/Services/`

### Warstwa Infrastructure
- Implementuje interfejsy z Core
- Rejestruj serwisy przez metody rozszerzające (wzorzec `AddApplication()`)
- Używaj `Azure.AI.OpenAI` (v2.x) i `Azure.Search.Documents` (v11.x)

### Wzorzec Result
- Używaj `Result` / `Result<T>` z `AzureAISearchRagHybrid.Core.Common`
- Błędy: `Error.NotFound(...)`, `Error.Unauthorized`, `Error.Forbidden`, `Error.Failure(...)`
- Nigdy nie zwracaj `null` z handlerów — zawsze używaj Result

---

## Konwencje kodowania

### Ogólne
- **Przestrzenie nazw ograniczone do pliku** (file-scoped namespaces) — zawsze
- **`sealed`** na wszystkich klasach handlerów
- **`private readonly`** pola wstrzykiwane przez konstruktor
- Guard clauses na górze (fail fast), happy path na dole
- Komentarze po **polsku** (projekt używa polskich XML docs)
- Komunikaty użytkownika w `Localization/Resources/` — nigdy hardcode w handlerach
- **Jedna klasa = jeden plik** — każda klasa, rekord, interfejs lub enum musi być w osobnym pliku .cs o nazwie identycznej z typem
- **Jeden mapper Mapperly = jeden plik** — każda klasa z atrybutem `[Mapper]` w osobnym pliku
- **Ciała metod i konstruktorów zawsze klamrami `{}`** — zakaz składni wyrażeniowej (`=>`) jako ciała metody, konstruktora lub właściwości. Wyjątek: krótkie lambdy jako argumenty (`.Select(x => x.Id)`)
- **Klamry `{}` przy `if`/`else`/`for`/`foreach`/`while`/`do` — zawsze**, nawet przy jednej linii

### Wzorzec ciała metod kontrolera (Query vs Command)
- **Query**: `var query = new ...Query(); Mediator.Send(query, ...)`
- **Command `[FromBody]` (POST)**: bezpośrednio `Mediator.Send(command, ...)`
- **Command z id z trasy (PUT/PATCH)**: `Mediator.Send(command with { Id = id }, ...)`
- **Command tylko z trasy (DELETE)**: `Mediator.Send(new DeleteXxxCommand(id), ...)`

```csharp
// GET — Query zawsze do zmiennej
var query = new GetAiModelsQuery();
var result = await Mediator.Send(query, cancellationToken);

// POST — Command [FromBody] bezpośrednio
var result = await Mediator.Send(command, cancellationToken);

// PUT — Command z id inline (with)
var result = await Mediator.Send(command with { Id = id }, cancellationToken);

// DELETE — Command inline new
var result = await Mediator.Send(new DeleteAiModelCommand(id), cancellationToken);
```

### Nazewnictwo
- Komendy: `CzynnośćObiektCommand` / `CzynnośćObiektCommandHandler` / `CzynnośćObiektCommandValidator`
- Zapytania: `GetObiektQuery` / `GetObiektQueryHandler`
- DTO: `ObiektDto`, `ObiektMapper` (statyczna klasa mappera, nie AutoMapper)
- Repozytoria: `I<Encja>Repository`

### Wstrzykiwanie zależności
- Rejestruj nowe serwisy w `DependencyInjection.cs` odpowiedniego projektu
- Warstwa Application: MediatR + FluentValidation rejestrowane automatycznie
- Warstwa Infrastructure: grupuj rejestracje według obszaru funkcjonalnego

### Async
- Wszystkie metody asynchroniczne kończą się na `Async`
- Zawsze przekazuj i używaj `CancellationToken`
- `ConfigureAwait(false)` w Infrastructure/Core; pomijaj w handlerach Application

### Walidacja
- Używaj FluentValidation (`AbstractValidator<TCommand>`)
- Walidacja uruchamia się automatycznie przez pipeline `ValidationBehavior<,>`
- Nie waliduj w handlerach, jeśli istnieje validator

---

## Testowanie

- Framework: **xUnit**
- Wzorzec: Arrange / Act / Assert
- Nazewnictwo klas testowych: `<TestowanaKlasa>Tests`
- Nazewnictwo metod testowych: `When<Warunek>Then<OczekiwanyWynik>`
- Mockuj tylko zewnętrzne zależności (repozytoria i serwisy zdefiniowane w interfejsach Core)
- Testy jednostkowe w `Tests.Unit`, integracyjne w `Tests.Integration`

### Wzorzec pliku testów: partial class split (setup / positive / negative)

Każdy zestaw testów jednostkowych **musi być rozbity na trzy pliki** przy użyciu `partial class`:

```
<NazwaKlasy>Tests.cs          ← setup: pola mock, konstruktor, metody pomocnicze
<NazwaKlasy>Tests.Positive.cs ← testy ścieżek sukcesu
<NazwaKlasy>Tests.Negative.cs ← testy błędów (pomijany gdy brak guard clauses)
```

#### Zasady
- Wszystkie trzy pliki deklarują identyczną sygnaturę `public partial class <NazwaKlasy>Tests`
- **Plik główny** (`.cs`): tylko pola `Mock<T>`, konstruktor, metody `BuildXxx`/`SetupXxx` — bez metod testowych
- **Plik `.Positive.cs`**: wyłącznie testy ścieżki sukcesu
- **Plik `.Negative.cs`**: wyłącznie testy błędów; pomijany gdy handler nie ma guard clauses
- Każdy plik importuje tylko `using` faktycznie przez siebie używane
- **`using Moq;` wymagane** w każdym pliku, który woła `.ReturnsAsync()`, `.Returns()`, `.Verify()`, `It`, `Times`
- Pliki `.Positive.cs` i `.Negative.cs` rejestrowane w `.csproj` z `<DependentUpon>`

#### Rejestracja w `.csproj`
```xml
<Compile Update="Application\Admin\AiModels\CreateAiModelCommandHandlerTests.Positive.cs">
  <DependentUpon>CreateAiModelCommandHandlerTests.cs</DependentUpon>
</Compile>
<Compile Update="Application\Admin\AiModels\CreateAiModelCommandHandlerTests.Negative.cs">
  <DependentUpon>CreateAiModelCommandHandlerTests.cs</DependentUpon>
</Compile>
```

#### Plik główny — wzorzec
```csharp
public partial class XxxCommandHandlerTests
{
    private readonly Mock<IXxxRepository>      _xxxMock         = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly XxxCommandHandler         _handler;

    public XxxCommandHandlerTests()
    {
        _handler = new XxxCommandHandler(_xxxMock.Object, _currentUserMock.Object);
    }

    private void SetupAdminUser(int userId = 1, string email = "admin@test.com")
    {
        _currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
        _currentUserMock.Setup(u => u.UserId).Returns(userId);
    }

    private static XxxCommand BuildCommand(string name = "default")
    {
        return new XxxCommand { Name = name };
    }
}
```

---

## Skill: split-tests

**Użycie:** `/split-tests <ścieżka-do-folderu>`

Dla każdego pliku `*.cs` w podanym folderze (bez sufiksu `.Positive`/`.Negative`):
1. Identyfikuje setup, testy pozytywne i negatywne
2. Tworzy trzy pliki partial class
3. Jeśli brak ścieżek negatywnych — nie tworzy `.Negative.cs`
4. Aktualizuje `.csproj` z `<DependentUpon>`
5. Uruchamia `dotnet build --no-restore` i naprawia błędy kompilacji

---

## Typowe wzorce

### Obsługa błędów w handlerach
```csharp
if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
{
    return Result.Failure<TResponse>(Error.Unauthorized);
}

var entity = await _repo.GetByIdAsync(id, cancellationToken);
if (entity is null)
{
    return Result.Failure<TResponse>(Error.NotFound(nameof(Entity), id));
}

if (entity.OwnerId != userId)
{
    return Result.Failure<TResponse>(Error.Forbidden);
}
```

---

## Technologie i pakiety

| Cel | Pakiet |
|---|---|
| Mediator | MediatR |
| Walidacja | FluentValidation |
| ORM | Microsoft.EntityFrameworkCore (SQL Server) |
| Wyszukiwanie | Azure.Search.Documents 11.x |
| AI / LLM | Azure.AI.OpenAI 2.x |
| Tokeny auth | System.IdentityModel.Tokens.Jwt |
| Haszowanie haseł | BCrypt.Net-Next |
| Lokalizacja | IStringLocalizer + pliki .resx |

---

## Czego NIE robić

- **Nie** dodawaj AutoMappera — projekt używa ręcznych statycznych klas mapperów
- **Nie** rzucaj wyjątków dla logiki biznesowej — używaj wzorca `Result`
- **Nie** dodawaj publicznych metod bez komentarzy XML doc
- **Nie** używaj `Task.Result` ani `.GetAwaiter().GetResult()` (sync-over-async)
- **Nie** twórz nowych abstrakcji/interfejsów, jeśli nie są potrzebne do testowania lub izolacji zewnętrznych zależności
- **Nie** hardcode'uj connection strings ani sekretów — używaj `IOptions<T>` / zmiennych środowiskowych
- **Nie** edytuj plików w `obj/` ani plików generowanych automatycznie (`*.g.cs`)
- **Nie** modyfikuj istniejących plików SQL w `database/AzureAISearchRagHybrid.DB/` (tabele, widoki, triggery, tabele audytowe, uprawnienia). Dozwolone: tylko nowy plik migracyjny w `Scripts/Versions/<nowa-wersja>/` na polecenie użytkownika.
