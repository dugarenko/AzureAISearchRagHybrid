# Instrukcje GitHub Copilot – AzureAISearchRagHybrid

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
- **Jedna klasa = jeden plik** — każda klasa, rekord, interfejs lub enum musi być w osobnym pliku .cs o nazwie identycznej z typem. Nigdy więcej niż jeden typ publiczny w jednym pliku.
- **Jeden mapper Mapperly = jeden plik** — każda klasa dekorowana atrybutem `[Mapper]` (Riok.Mapperly) musi być w osobnym pliku. Jeden plik = jedna klasa mapująca jeden typ źródłowy na jeden typ docelowy. Nazwa pliku = nazwa klasy, np. `UserSummaryMapper.cs`.
- **Ciała metod i konstruktorów zawsze klamrami `{}`** — niedozwolone jest stosowanie składni wyrażeniowej (`=>`) jako ciała metody, konstruktora lub właściwości. Zamiast `public string Foo() => "bar";` pisać `public string Foo() { return "bar"; }`. Zamiast `public Foo() => _x = 1;` pisać `public Foo() { _x = 1; }`. Wyjątek: krótkie lambdy przekazywane jako argumenty (np. `.Select(x => x.Id)`) są dozwolone.
- **Klamry `{}` przy `if`/`else`/`for`/`foreach`/`while`/`do` — zawsze** — każda instrukcja musi mieć ciało otoczone klamrami `{}`, nawet przy jednej linii. Niedozwolone: `if (x is null) return;`. Wymagane: `if (x is null) { return; }`.

### Wzorzec ciała metod kontrolera (Query vs Command)
Metody kontrolera wysyłające przez MediatR stosują różny wzorzec w zależności od typu:
- **Query** (`...Query`): jawna deklaracja do zmiennej `var query = new ...Query();`, potem `Mediator.Send(query, ...)`.
- **Command `[FromBody]`** (POST): bezpośrednio `Mediator.Send(command, ...)` — bez pośredniej zmiennej.
- **Command z id z trasy** (PUT/PATCH): `Mediator.Send(command with { Id = id }, ...)` — inline, bez pośredniej zmiennej.
- **Command tylko z trasy** (DELETE): `Mediator.Send(new DeleteXxxCommand(id), ...)` — inline, bez pośredniej zmiennej.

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

Każdy zestaw testów jednostkowych dla jednej klasy (np. handlera, validatora, serwisu) **musi być rozbity na trzy pliki** przy użyciu `partial class`. Jest to obowiązujący wzorzec dla wszystkich nowych i modyfikowanych testów.

#### Struktura plików

```
<NazwaKlasy>Tests.cs          ← setup: pola mock, konstruktor, metody pomocnicze (BuildXxx, SetupXxx)
  | <NazwaKlasy>Tests.Positive.cs  ← testy ścieżek sukcesu (IsSuccess, IsValid, happy-path)
  | <NazwaKlasy>Tests.Negative.cs  ← testy błędów (Unauthorized, NotFound, Conflict, IsFailure)
```

Przykład dla `CreateAiModelCommandHandler`:
```
CreateAiModelCommandHandlerTests.cs          ← partial class: setup
  | CreateAiModelCommandHandlerTests.Positive.cs
  | CreateAiModelCommandHandlerTests.Negative.cs
```

#### Zasady

- Wszystkie trzy pliki deklarują **identyczną sygnaturę** `public partial class <NazwaKlasy>Tests`
- **Plik główny** (`.cs`) zawiera wyłącznie: pola `Mock<T>`, konstruktor, metody `BuildXxx`/`SetupXxx` — **bez żadnych metod testowych**
- **Plik `.Positive.cs`** zawiera wyłącznie testy weryfikujące ścieżkę sukcesu
- **Plik `.Negative.cs`** zawiera wyłącznie testy weryfikujące przypadki błędów; **pomijany**, gdy handler/validator nie posiada żadnych guard clauses ani logiki błędów
- Każdy plik importuje tylko `using` faktycznie przez siebie używane (`using Moq;` wymagany w każdym pliku, który woła `.ReturnsAsync()`, `.Returns()`, `.Verify()`, `It`, `Times`)
- **Pliki `.Positive.cs` i `.Negative.cs` rejestrowane w `.csproj`** z `<DependentUpon>` wskazującym na plik główny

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

### Skill: split-tests — rozbijanie plików testów na partial class

Gdy zostaniesz poproszony o rozbicie pliku testów, zastosuj poniższe zasady.

**Użycie:** `/split-tests <ścieżka-do-folderu>`

Przykład: `/split-tests Application/Admin/Users`

#### Co robi skill

Dla każdego pliku `*.cs` w podanym folderze (który nie ma jeszcze sufiksu `.Positive` ani `.Negative`):

1. **Analizuje plik źródłowy** — identyfikuje:
   - setup: pola (`Mock<T>`, handler, validator), konstruktor, metody pomocnicze (`SetupAdminUser`, `BuildXxx`, `SetupXxx`)
   - testy pozytywne: metody testujące ścieżki sukcesu (`IsSuccess`, `IsValid`, stan obiektu po happy-path)
   - testy negatywne: metody testujące błędy (`Unauthorized`, `NotFound`, `Conflict`, `IsFailure`, `ShouldFail`, `ShouldHaveValidationError`)

2. **Tworzy trzy pliki:**
   - `OriginalName.cs` — tylko setup (partial class), bez metod testowych
   - `OriginalName.Positive.cs` — testy sukcesu (partial class)
   - `OriginalName.Negative.cs` — testy błędów (partial class)

3. **Jeśli brak ścieżek negatywnych** (handler nie ma auth guard, walidacji ani logiki warunkowej zwracającej błąd) — nie tworzy pliku `.Negative.cs` i nie dodaje go do `.csproj`.

4. **Aktualizuje `.csproj`** — dodaje `<DependentUpon>` dla każdego nowego pliku w `<ItemGroup>` z istniejącymi wpisami `<Compile Update>`.

5. **Uruchamia `dotnet build --no-restore`** i naprawia błędy kompilacji.

#### Zasady tworzenia plików

**Plik główny (`OriginalName.cs`):**
- Deklaracja klasy: `public partial class NazwaKlasyTests`
- Zawiera: pola mock, pole handlera/validatora, konstruktor, metody pomocnicze
- `using` tylko dla typów używanych w setupie
- Zawsze `using Moq;`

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
        _currentUserMock.Setup(u => u.UserId).Returns(userId);
    }
}
```

**Plik pozytywny (`OriginalName.Positive.cs`):**
- `using` tylko dla typów faktycznie użytych w tym pliku
- **Zawsze `using Moq;`** gdy jakikolwiek test woła `.ReturnsAsync()`, `.Returns()`, `.Verify()`, `Times`, `It`
- `using FluentAssertions;` zawsze

**Plik negatywny (`OriginalName.Negative.cs`):**
- `using AzureAISearchRagHybrid.Core.Common;` gdy używa `ErrorType`
- `using Moq;` gdy używa `.Setup()`, `.Returns()`, `.ReturnsAsync()`, `It`, `Times`
- `using FluentAssertions;` zawsze

#### Wzorzec `<DependentUpon>` w `.csproj`

Plik `.csproj` projektu testowego: `tests/AzureAISearchRagHybrid.Tests.Unit/AzureAISearchRagHybrid.Tests.Unit.csproj`

```xml
<Compile Update="Application\Admin\Xxx\XxxCommandHandlerTests.Positive.cs">
  <DependentUpon>XxxCommandHandlerTests.cs</DependentUpon>
</Compile>
<Compile Update="Application\Admin\Xxx\XxxCommandHandlerTests.Negative.cs">
  <DependentUpon>XxxCommandHandlerTests.cs</DependentUpon>
</Compile>
```

#### Kluczowe zasady split-tests
- **Minimalne `using`** — każdy plik importuje tylko to, czego sam używa
- **`using Moq;` jest wymagane** w każdym pliku, który woła `.ReturnsAsync()` (metoda rozszerzenia Moq)
- **Brak komentarzy sekcji** (`// Sukces`, `// Błędy`) — sekcje zastępują osobne pliki
- **Brak pliku `.Negative.cs`** gdy handler nie ma żadnych guard clauses
- **`partial class`** — wszystkie trzy pliki muszą mieć identyczną sygnaturę klasy
- **Namespace** — identyczny we wszystkich trzech plikach, wynikający z lokalizacji w folderze
- Po zakończeniu uruchom build i napraw ewentualne błędy kompilacji

---

## Typowe wzorce

### Dodawanie nowej komendy
1. Utwórz `Application/<Domena>/Commands/<Funkcja>/<Funkcja>Command.cs` — rekord implementujący `IRequest<Result<TResponse>>`
2. Utwórz `<Funkcja>CommandHandler.cs` — sealed class, wstrzykiwanie przez konstruktor, guard clauses na górze
3. Utwórz `<Funkcja>CommandValidator.cs` — jeśli wymagana walidacja wejścia
4. Dodaj metodę do interfejsu repozytorium/serwisu w Core, jeśli potrzebna
5. Zaimplementuj w Infrastructure, jeśli dodano nową metodę serwisu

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
- **Nie** modyfikuj istniejących plików SQL w projekcie bazodanowym `database/AzureAISearchRagHybrid.DB/` — zakaz edycji tabel (`dbo/Tables/`), widoków (`dbo/Views/`), triggerów (`Database Triggers/`), tabel audytowych (`audit/`) i uprawnień (`Security/`, `Scripts/Security/`). Jedyne dozwolone działanie to utworzenie nowego pliku migracyjnego w `database/AzureAISearchRagHybrid.DB/Scripts/Versions/<nowa-wersja>/`. Jeśli schemat wymaga zmiany: poinformuj użytkownika, który sam edytuje pliki struktury, a następnie utwórz plik migracji wyłącznie na jego polecenie.
