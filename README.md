# AzureAISearchRagHybrid

> Przykładowa aplikacja typu **RAG (Retrieval-Augmented Generation)** zbudowana na platformie Azure.
> Łączy **Azure AI Search** (wyszukiwanie hybrydowe: wektorowe + pełnotekstowe) z **Azure OpenAI**
> (`gpt-5.4-mini` i `text-embedding-3-large`) na backendzie **ASP.NET Core 9** i frontencie **Angular 19**.

---

## Spis treści

1. [Czym jest ten projekt](#1-czym-jest-ten-projekt)
2. [Architektura](#2-architektura)
   - [Diagram wysokopoziomowy](#diagram-wysokopoziomowy)
   - [Warstwy backendu](#warstwy-backendu)
   - [Wzorce projektowe](#wzorce-projektowe)
3. [Stos technologiczny](#3-stos-technologiczny)
4. [Struktura projektu](#4-struktura-projektu)
5. [Wymagania wstępne](#5-wymagania-wstępne)
6. [Konfiguracja środowiska](#6-konfiguracja-środowiska)
   - [Konfiguracja IIS](#konfiguracja-iis)
   - [Konfiguracja bazy danych](#konfiguracja-bazy-danych)
   - [User Secrets (.NET)](#user-secrets-net)
   - [Zmienne środowiskowe IIS](#zmienne-środowiskowe-iis)
   - [Zmienne środowiskowe Angular](#zmienne-środowiskowe-angular)
7. [Uruchomienie aplikacji](#7-uruchomienie-aplikacji)
8. [Autoryzacja](#8-autoryzacja)
   - [Konta testowe](#konta-testowe)
   - [Rejestracja i aktywacja konta](#rejestracja-i-aktywacja-konta)
   - [Logowanie i JWT](#logowanie-i-jwt)
9. [Przepływ RAG](#9-przepływ-rag)
   - [Czat z dokumentami](#czat-z-dokumentami)
   - [Przesyłanie dokumentów przez użytkownika](#przesyłanie-dokumentów-przez-użytkownika)
10. [Schemat bazy danych](#10-schemat-bazy-danych)
11. [Frontend — Web.Client](#11-frontend--webclient)
12. [Frontend — Web.Admin](#12-frontend--webadmin)
13. [Endpointy API](#13-endpointy-api)
14. [Uruchamianie testów](#14-uruchamianie-testów)
15. [Azure AI Search — przykładowe zapytania diagnostyczne](#15-azure-ai-search--przykładowe-zapytania-diagnostyczne)

---

## 1. Czym jest ten projekt

System **RAG (Retrieval-Augmented Generation)** umożliwia zadawanie pytań w języku naturalnym i otrzymywanie odpowiedzi generowanych przez model `gpt-5.4-mini` na podstawie własnych dokumentów zaindeksowanych w Azure AI Search.

```
Użytkownik zadaje pytanie
    ↓
Pytanie jest zamieniane na wektor (text-embedding-3-large, 3072 dim)
    ↓
Azure AI Search — wyszukiwanie hybrydowe: BM25 + HNSW cosine
    ↓
Pasujące fragmenty dokumentów trafiają jako kontekst do gpt-5.4-mini
    ↓
Model generuje odpowiedź opartą wyłącznie na dostarczonym kontekście
    ↓
Użytkownik widzi odpowiedź wraz ze źródłami
```

**Dwa frontendy:**

| Frontend | Port (dev) | Opis |
|---|---|---|
| **Web.Client** | `4500` | Panel użytkownika: czat RAG, przesyłanie dokumentów, ustawienia |
| **Web.Admin** | `4501` | Panel administracyjny: weryfikacja dokumentów, źródła danych, import, konfiguracja RAG, modele AI, indeksy, użytkownicy |

---

## 2. Architektura

### Diagram wysokopoziomowy

```
┌──────────────────────────────────────┐  ┌──────────────────────────────────┐
│          Angular 19 (SPA)            │  │        Angular 19 (SPA)          │
│  AzureAISearchRagHybrid.Web.Client   │  │  AzureAISearchRagHybrid.Web.Admin│
│  panel użytkownika                   │  │  panel administracyjny           │
│  localhost:4500                      │  │  localhost:4501                  │
└─────────────────┬────────────────────┘  └───────────────┬──────────────────┘
                  │                                       │
                  └───────────────────┬───────────────────┘
                                      │ HTTP / REST (JWT Bearer)
                     ┌────────────────▼───────────────────────────────────┐
                     │            ASP.NET Core 9 Web API                  │
                     │           AzureAISearchRagHybrid.Api               │
                     │           http://localhost:7001  (IIS)             │
                     ├────────────────────────────────────────────────────┤
                     │  Application — CQRS / MediatR / FluentValidation   │
                     ├────────────────────────────────────────────────────┤
                     │  Infrastructure — EF Core, Azure SDK, SMTP         │
                     ├────────────────────────────────────────────────────┤
                     │  Core — Entities, Interfaces, Enums, Result<T>     │
                     └──────────────┬───────────────────┬─────────────────┘
                                    │                   │
                              SQL Server         Azure Services
                             (EF Core 9)  (Azure AI Search + Azure OpenAI)
```

#### Application

Logika biznesowa. Używa wyłącznie interfejsów z Core — brak zależności.

```
Application/
├── Auth/           — LoginCommand, RegisterCommand, ActivateAccountCommand
├── Chat/           — SendMessageCommand
├── Conversations/  — CRUD konwersacji (komendy + zapytania + DTO)
├── Documents/      — UploadDocumentCommand, GetMyDocumentsQuery
├── UserSettings/   — UpdateUserSettingsCommand, GetUserSettingsQuery
├── Admin/
│   ├── AiModels/
│   ├── ApplicationSettings/
│   ├── ColorSchemes/
│   ├── DataSources/
│   ├── DataSourceTypes/
│   ├── Diagnostics/
│   ├── DocumentReviews/    — ApproveDocumentCommand, RejectDocumentCommand
│   ├── ImportJobs/
│   ├── PromptTemplates/
│   ├── RagSettings/
│   ├── SearchIndexes/
│   └── Users/
└── Common/
    └── Behaviors/  — ValidationBehavior, LoggingBehavior, PerformanceBehavior
```

**MediatR Pipeline Behaviors** (uruchamiane dla każdego żądania):

| Behavior | Działanie |
|---|---|
| `ValidationBehavior` | Uruchamia FluentValidation; przy błędach zwraca `Result.Failure` zamiast rzucać wyjątek |
| `LoggingBehavior` | Loguje nazwę żądania, czas wykonania i status; maskuje pola wrażliwe (Password, ApiKey, Secret…) |
| `PerformanceBehavior` | Loguje ostrzeżenie gdy handler działa powyżej 500 ms |

#### Infrastructure

Implementacje interfejsów z Core:

```
Infrastructure/
├── AppDbContext.cs           — EF Core DbContext (partial, scaffold); OnModelCreating z wartościami domyślnymi
├── Repositories/             — BaseRepository<T> + specyficzne implementacje (IUserRepository, IConversationRepository…)
├── Configuration/            — strongly-typed opcje: JwtOptions, AzureSearchOptions, AzureOpenAIOptions, EmailOptions, DatabaseOptions
├── OpenAI/                   — AzureOpenAIChatService, AzureOpenAIEmbeddingService, RagPromptBuilder
├── Search/                   — AzureSearchService (hybrid: BM25 + vector)
├── Rag/                      — RagOrchestrator (embed → search → prompt → chat)
├── Import/                   — ImportOrchestrator + ManualDocumentImporter + IDocumentChunker
├── Security/                 — PasswordHasher (BCrypt cost=12), JwtTokenService, CurrentUserService
├── Email/                    — SmtpEmailService
├── Caching/                  — in-memory cache
├── Diagnostics/              — DiagnosticsService (status połączeń z Azure AI Search, OpenAI, SQL)
├── Localization/             — lokalizacja komunikatów infrastrukturalnych
└── DependencyInjection.cs    — rejestracja wszystkich serwisów w DI
```

#### EF Core — aktualizacja encji po zmianie schematu

`AppDbContext` jest klasą `partial` wygenerowaną przez EF Core scaffold.

Scaffold wykonujemy z konsoli **Package Manager Console** w Visual Studio (`Tools → NuGet Package Manager → Package Manager Console`). Ustaw **Default project** na `AzureAISearchRagHybrid.Infrastructure`, a następnie uruchom:

```
dotnet ef dbcontext scaffold "Server=localhost;Database=AzureAISearchRagHybrid;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --project backend/AzureAISearchRagHybrid.Infrastructure --output-dir ../AzureAISearchRagHybrid.Core/Entities --namespace AzureAISearchRagHybrid.Core.Entities --context AppDbContext --context-dir . --context-namespace AzureAISearchRagHybrid.Infrastructure --data-annotations --no-onconfiguring --force
```

> Zastąp `localhost` nazwą swojej instancji. Pełna komenda w: [`backend/AzureAISearchRagHybrid.Infrastructure/Scaffold.txt`](backend/AzureAISearchRagHybrid.Infrastructure/Scaffold.txt)

**Pliki niepodlegające nadpisaniu przez scaffold:**

| Plik | Zawartość |
|---|---|
| `User.Extensions.cs` | `[NotMapped] string FullName` |
| `ImportJob.Extensions.cs` | `[NotMapped] bool IsCompleted`, `[NotMapped] int SkippedItems` |


#### Api

Warstwa HTTP. Przyjmuje żądania i deleguje do `IMediator`, odpowiedź HTTP mapuje na `Result<T>`.

Kontrolery dziedziczą po `ApiControllerBase`, który dostarcza metody `HandleResult()` i `HandleCreatedResult()`. Mapowanie błędów: `NotFound → 404`, `Unauthorized → 401`, `Conflict → 409`, `Validation → 400`.

### Wzorce projektowe

| Wzorzec | Gdzie | Po co |
|---|---|---|
| **Clean Architecture** | Warstwy: Core / Application / Infrastructure / Api | Brak zależności logiki od frameworków i zewnętrznych usług |
| **CQRS** | Application — Commands vs Queries przez MediatR | Oddzielenie zapisu od odczytu |
| **Result Pattern** | `Core/Common/Result.cs` | Jawna obsługa błędów bez wyjątków biznesowych |
| **Repository** | `Infrastructure/Repositories/` | Abstrakcja dostępu do danych |
| **Options Pattern** | `Infrastructure/Configuration/*.Options.cs` | Strongly-typed konfiguracja walidowana przy starcie |
| **Pipeline Behavior** | `Application/Common/Behaviors/` | Cross-cutting concerns bez powielania kodu w handlerach |
| **Soft Delete** | `IsDeleted` na User, Conversation, DataSource, SourceDocument | Zachowanie historii bez fizycznego usuwania rekordów |

---

## 3. Stos technologiczny

| Warstwa | Technologia | Wersja |
|---|---|---|
| Backend | ASP.NET Core | 9.0 |
| Język | C# | 13 |
| ORM | Entity Framework Core | 9.0.14 |
| CQRS | MediatR | 12.5.0 |
| Walidacja | FluentValidation | 12.1.1 |
| Mapowanie DTO | Riok.Mapperly | 4.3.1 |
| Hasła | BCrypt.Net-Next | 4.1.0 (cost=12) |
| JWT | System.IdentityModel.Tokens.Jwt | 8.17.0 |
| Logowanie | Serilog.AspNetCore | 10.0.0 |
| Dokumentacja API | Swashbuckle.AspNetCore | 7.3.2 |
| Baza danych | SQL Server 2025 | — |
| Collation | Polish_CI_AS | — |
| LLM | Azure OpenAI (`gpt-5.4-mini`) | — |
| Embeddingi | Azure OpenAI (`text-embedding-3-large`) | 3072 dim |
| Wyszukiwanie | Azure AI Search (BM25 + HNSW cosine) | — |
| Frontend | Angular | 19.2.23 |
| Komponenty UI | Angular Material | 19.2.23 |
| Język (frontend) | TypeScript | 5.7.2 |
| Node.js | LTS | 20.19.0 |
| Testy (.NET) | xUnit + Moq + FluentAssertions | 2.9.3 / 4.20.72 / 8.9.0 |

---

## 4. Struktura projektu

```
AzureAISearchRagHybrid/
│
├── backend/
│   ├── AzureAISearchRagHybrid.Api/              # ASP.NET Core 9 Web API
│   ├── AzureAISearchRagHybrid.Application/      # CQRS: komendy, zapytania, walidatory, DTO
│   ├── AzureAISearchRagHybrid.Core/             # Encje, interfejsy, enums, Result<T>
│   ├── AzureAISearchRagHybrid.Infrastructure/   # EF Core, Azure SDK, SMTP, Security
│   └── AzureAISearchRagHybrid.Localization/     # Zasoby (pl, en, de)
│
├── tests/
│   └── AzureAISearchRagHybrid.Tests.Unit/       # xUnit + Moq + FluentAssertions
│
├── frontend/
│   ├── AzureAISearchRagHybrid.Web.Client/       # Angular 19 — panel użytkownika (port 4500)
│   └── AzureAISearchRagHybrid.Web.Admin/        # Angular 19 — panel administracyjny (port 4501)
│
├── database/
│   └── AzureAISearchRagHybrid.DB/               # SQL Server Database Project (SSDT)
│       ├── dbo/
│       │   ├── Tables/                          # 21 tabel (.sql)
│       │   └── Views/                           # 3 widoki raportowe (.sql)
│       └── Scripts/
            └── Security/
│               ├── 0-readme.txt                 # Dane logowania kont testowych
│               └── 1-add-iis-apppool-login.sql  # Login puli aplikacji IIS → SQL Server
│           └── Versions/1.0.0.0/Create/
│               ├── AzureAISearchRagHybrid_Create_1.0.0.0.sql  # DDL: tabele, indeksy, widoki
│               └── AzureAISearchRagHybrid_Data_1.0.0.0.sql    # Seed: role, konta, konfiguracja RAG
│
├── scripts/
│   ├── set-iis-env-vars.ps1                     # Zapisz sekrety w konfiguracji IIS
│   └── set-windows-env-vars.ps1                 # Zapisz sekrety w zmiennych środowiskowych systemu Winsows
│
├── docs/
│   ├── azure-search-explorer-queries.md         # Przykładowe zapytania do Azure Search Explorer
│   └── seed-documents/                          # Przykładowe dokumenty do zaindeksowania (DOC-001…DOC-008)
│
├── AzureAISearchRagHybrid.All.sln               # Solucja zbiorcza (backend + frontendy + baza)
├── AzureAISearchRagHybrid.Api.sln               # Backend .NET
├── AzureAISearchRagHybrid.Web.Client.sln        # Frontend Web.Client
├── AzureAISearchRagHybrid.Web.Admin.sln         # Frontend Web.Admin
├── AzureAISearchRagHybrid.DB.sln                # Baza danych (SSDT)
└── AzureAISearchRagHybrid.Tests.Unit.sln        # Testy jednostkowe
```

---

## 5. Wymagania wstępne

### Narzędzia

| Narzędzie | Wersja | Link |
|---|---|---|
| Windows 10/11 | 64-bit | https://www.microsoft.com/windows |
| SQL Server 2025 | — | https://www.microsoft.com/pl-pl/sql-server/sql-server-downloads |
| Visual Studio 2026 | 18+ | https://visualstudio.microsoft.com |
| ASP.NET Core Runtime | 9.0.15 | https://dotnet.microsoft.com/en-us/download/dotnet/9.0 |
| ASP.NET Core Runtime - Windows Hosting Bundle | 9.0.15 | https://builds.dotnet.microsoft.com/dotnet/aspnetcore/Runtime/9.0.15/dotnet-hosting-9.0.15-win.exe |
| SQL Server Data Tools (SSDT) for Visual Studio | | https://learn.microsoft.com/en-us/sql/ssdt/download-sql-server-data-tools-ssdt?view=sql-server-ver17&tabs=vs2026 |
| Node.js przez nvm-windows | 20.19.0 | https://github.com/coreybutler/nvm-windows/releases |
| Angular CLI | 19.2.23 | https://angular.io/cli |

### ASP.NET Core Runtime

```powershell
dotnet --version   # 9.0.15+
```

### Node.js przez nvm-windows

```powershell
# Instalacja nvm-windows
nvm install 20.19.0 # instalacja wskazanej wersji
nvm use 20.19.0     # ustawienie domyślnej wersji
node --version      # v20.19.0
npm --version       # 10.8.2
```

### Angular CLI

```powershell
npm install -g @angular/cli@19
ng version # Angular CLI: 19.2.23
```

### Usługi Azure

| Usługa | Cel |
|---|---|
| **Azure AI Search** | Przechowywanie i przeszukiwanie wektorów dokumentów |
| **Azure OpenAI** | Embeddingi (`text-embedding-3-large`, 3072 dim) i odpowiedzi czatu (`gpt-5.4-mini`) |
| **Serwer SMTP** | Wysyłanie emaili aktywacyjnych (nie wymagane w ramach testów lokalnych) |

> Do testowania emaili lokalnie: **MailHog** https://github.com/mailhog/MailHog
> port SMTP: `1025`, UI: `http://localhost:8025`

---

## 6. Konfiguracja środowiska

### Konfiguracja IIS

#### Struktura hostowania

Oba frontendy skonfigurowane są w `apiBaseUrl: ''` (relatywny URL, to samo origin). API działa w ramach witryny IIS o nazwie `www.rag-space.app-api`.

#### Wymagania IIS

- **[URL Rewrite](https://www.iis.net/downloads/microsoft/url-rewrite)** — wymagany do obsługi SPA fallback (Angular Router)
- **[ASP.NET Core Runtime - Windows Hosting Bundle](https://builds.dotnet.microsoft.com/dotnet/aspnetcore/Runtime/9.0.15/dotnet-hosting-9.0.15-win.exe)** — po instalacji: `iisreset`

#### Kroki uruchomienia

Utwórz aplikację o nazwie `www.rag-space.app-api` wskazującą na katalog `backend/AzureAISearchRagHybrid.Api`. Ustaw **Application Pool** na `No Managed Code` i **Identity** na `ApplicationPoolIdentity`.

**1. Uprawnienia do folderów**

Pula aplikacji `www.rag-space.app-api` musi mieć dostęp do katalogu projektu Api.

**2. Dostęp puli aplikacji do SQL Server**

Uruchom [`database/AzureAISearchRagHybrid.DB/Scripts/Security/1-add-iis-apppool-login.sql`](database/AzureAISearchRagHybrid.DB/Scripts/Security/1-add-iis-apppool-login.sql). Skrypt nadaje puli uprawnienia `db_datareader` i `db_datawriter`.

**3. Sekrety aplikacji**

Uzupełnij wartości w [`scripts/set-iis-env-vars.ps1`](scripts/set-iis-env-vars.ps1) i uruchom jako Administrator. Skrypt zapisuje sekrety w konfiguracji IIS witryny `www.rag-space.app-api`.

**4. SPA Fallback:**

Oba frontendy zawierają gotowy `web.config` w katalogu `public/` — kopiowany automatycznie do `dist/` podczas budowania.

### Konfiguracja bazy danych

#### Tworzenie bazy

```sql
CREATE DATABASE [AzureAISearchRagHybrid]
    COLLATE Polish_CI_AS;
GO
```

#### Uruchamianie skryptów

Skrypty uruchamiamy w kolejności:

| Kolejność | Plik | Opis |
|---|---|---|
| 1 | `Scripts/Versions/1.0.0.0/Create/AzureAISearchRagHybrid_Create_1.0.0.0.sql` | DDL: tabele, indeksy, widoki, wartości domyślne |
| 2 | `Scripts/Versions/1.0.0.0/Create/AzureAISearchRagHybrid_Data_1.0.0.0.sql` | Seed: role, konta testowe, konfiguracja RAG, szablony promptów |

Oba skrypty wymagają trybu **SQLCMD** (`Query → SQLCMD Mode`).

> Dane logowania kont testowych: [`database/AzureAISearchRagHybrid.DB/Scripts/Security/0-readme.txt`](database/AzureAISearchRagHybrid.DB/Scripts/Security/0-readme.txt)

#### Azure AI Search — tworzenie indeksu

Indeks tworzy i aktualizuje **aplikacja Admin** — nie wymaga ręcznej pracy w Azure Portal.

1. Zaloguj się do panelu **Web.Admin**
2. Przejdź do **Search Indexes** → wybierz edytuj
3. Kliknij **Zapisz zmiany** — indeks zostanie utworzony w usłudze Azure AI Search (jeśli nie istniał)

> Schemat indeksu przechowywany jest w tabeli `dbo.SearchIndexes` (kolumna `IndexSchema` jako JSON).

### User Secrets (.NET)

> Wrażliwe dane **nigdy nie trafiają do repozytorium**. Plik `appsettings.json` zawiera wyłącznie niesekretne wartości domyślne.

Używane przy uruchamianiu z Visual Studio lub `dotnet run`:

```powershell
cd backend/AzureAISearchRagHybrid.Api
dotnet user-secrets init

# Connection string
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=AzureAISearchRagHybrid;Trusted_Connection=True;TrustServerCertificate=True;"

# Azure AI Search
dotnet user-secrets set "AzureAISearch:Endpoint" "https://<twoja-usluga>.search.windows.net"
dotnet user-secrets set "AzureAISearch:ApiKey"   "<twoj-klucz>"

# Azure OpenAI
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<twoja-usluga>.openai.azure.com/"
dotnet user-secrets set "AzureOpenAI:ApiKey"   "<twoj-klucz>"

# JWT Secret (min. 64 znaki Base64)
# Generuj: $b = New-Object byte[] 64; [Security.Cryptography.RNGCryptoServiceProvider]::new().GetBytes($b); [Convert]::ToBase64String($b)
dotnet user-secrets set "Authentication:Jwt:Secret"   "<wygenerowany-sekret>"
dotnet user-secrets set "Authentication:Jwt:Issuer"   "AzureAISearchRagHybrid"
dotnet user-secrets set "Authentication:Jwt:Audience" "AzureAISearchRagHybrid-Client"

# SMTP (przykład dla MailHog)
dotnet user-secrets set "Email:SmtpHost"    "localhost"
dotnet user-secrets set "Email:SmtpPort"    "1025"
dotnet user-secrets set "Email:EnableSsl"   "false"
dotnet user-secrets set "Email:FromAddress" "noreply@localhost"
dotnet user-secrets set "Email:AppBaseUrl"  "http://localhost:4500"

dotnet user-secrets list   # weryfikacja
```

### Zmienne środowiskowe IIS (alternatywa dla pliku User Secrets)

Przy uruchamianiu API przez IIS (profil **IIS Local**) User Secrets są niedostępne. Skrypt zapisuje sekrety bezpośrednio w konfiguracji IIS (`applicationHost.config`):

```powershell
# Uzupełnij wartości w skrypcie, następnie uruchom jako Administrator
.\scripts\set-iis-env-vars.ps1
```

### Zmienne środowiskowe systemu Windows (alternatywa dla zmiennych środowiskowych IIS)

Przy uruchamianiu API przez IIS (profil **IIS Local**) User Secrets są niedostępne. Skrypt zapisuje sekrety bezpośrednio w konfiguracji systemu Windows:

```powershell
# Uzupełnij wartości w skrypcie, następnie uruchom jako Administrator
.\set-windows-env-vars.ps1
```

### Zmienne środowiskowe Angular

| Plik | Profil | apiBaseUrl |
|---|---|---|
| `src/environments/environment.ts` | `ng serve` (dev) | `http://localhost:7001` |
| `src/environments/environment.prod.ts` | `npm run build` (prod) | `''` (relatywny, to samo origin) |

Oba frontendy (Web.Client i Web.Admin) mają identyczną strukturę plików środowiskowych.

---

## 7. Uruchomienie aplikacji

**Kolejność startu:** najpierw API, potem frontendy.

### Backend (API)

Profil **IIS Local** (Visual Studio → `F5` lub `Ctrl+F5`):

| URL | Opis |
|---|---|
| `http://localhost:7001` | HTTP — używany przez Angular w trybie dev |
| `http://localhost:7001/swagger` | Swagger UI |

### Frontend Web.Client (port 4500)

```powershell
cd frontend/AzureAISearchRagHybrid.Web.Client
npm install
npm start          # → http://localhost:4500
```

### Frontend Web.Admin (port 4501)

```powershell
cd frontend/AzureAISearchRagHybrid.Web.Admin
npm install
npm start          # → http://localhost:4501
```

### Health checks

| Endpoint | Opis |
|---|---|
| `GET /health` | Liveness probe — status procesu |
| `GET /health/ready` | Readiness probe — baza danych + Azure AI Search |

---

## 8. Autoryzacja

### Konta testowe

Baza danych zawiera dwa wstępnie skonfigurowane, aktywne konta (szczegóły w [`database/AzureAISearchRagHybrid.DB/Scripts/Security/0-readme.txt`](database/AzureAISearchRagHybrid.DB/Scripts/Security/0-readme.txt)):

| Email | Rola | Panel |
|---|---|---|
| `admin@example.com` | Admin | Web.Admin |
| `jan.kowalski@example.com` | User | Web.Client |

Konta mają `IsActive=true` — logowanie bez aktywacji emailem.

---

## 9. Przepływ RAG

### Czat z dokumentami

```
POST /api/v1/conversations/{id}/messages { question }
    ↓
SendMessageCommandHandler → RagOrchestrator.ProcessQuestionAsync(RagRequest)

    1. Walidacja RagSettings
       — musi istnieć aktywna konfiguracja z powiązanym SearchIndex, ChatModel i EmbeddingModel

    2. EMBED pytania
       IEmbeddingService → Azure OpenAI text-embedding-3-large → float[3072]

    3. HYBRID SEARCH
       ISearchService → Azure AI Search: BM25 (title, content, tags) + HNSW cosine (contentVector)
       → Lista SearchResult (dokument + relevance score)

    4. BUDOWA PROMPTU
       IPromptBuilder → wstawia fragmenty dokumentów do szablonu PromptTemplate
       → systemPrompt z kontekstem i historią konwersacji

    5. GENEROWANIE ODPOWIEDZI
       IChatCompletionService → Azure OpenAI gpt-5.4-mini → ChatCompletionResult (answer, tokens, finishReason)

    6. ZAPIS DO BAZY
       ConversationMessage (role: User) + ConversationMessage (role: Assistant)
       MessageSource dla każdego źródła
       SaveChangesAsync()
    ↓
SendMessageResponse { message, answer, sources: [{ title, score, excerpt, sourceType }] }
```

### Przesyłanie dokumentów przez użytkownika

```
POST /api/v1/documents { fileName, contentType, rawContent }
    ↓
DocumentUpload { Status=AwaitingReview }

GET  /api/v1/admin/document-reviews         — admin widzi kolejkę

POST /api/v1/admin/document-reviews/{id}/approve
    ↓
DocumentUpload.Status=Approved
SourceDocument { Status=Pending, DataSource.Type=Manual }

ImportOrchestrator (tło):
    ↓
Wykrywa SourceDocument.Status=Pending, DataSource.Type=Manual
Pobiera RawContent z DocumentUploads
IDocumentChunker → podział na chunki
IEmbeddingService → wektory dla każdego chunka
ISearchService → indeksuje w Azure AI Search
Status: Indexing → Indexed / Failed
```

> Przykładowe dokumenty do testów: [`docs/seed-documents/`](docs/seed-documents/)

---

## 10. Schemat bazy danych

### Tabele

| Tabela | Opis | Soft Delete |
|---|---|---|
| `Users` | Użytkownicy systemu | Tak |
| `Roles` | Definicje ról | Nie |
| `UserRoles` | Powiązanie użytkownik–rola | Nie |
| `UserSettings` | Preferencje użytkownika | Nie |
| `Conversations` | Sesje czatu | Tak |
| `ConversationMessages` | Wiadomości w konwersacji | Nie |
| `MessageSources` | Dokumenty źródłowe powołane w odpowiedzi | Nie |
| `DataSources` | Źródła danych do importu | Tak |
| `DataSourceTypes` | Typy źródeł (Manual, FileSystem, Database, Api) | Nie |
| `SourceDocuments` | Zaindeksowane dokumenty | Tak |
| `DocumentUploads` | Dokumenty przesłane przez użytkowników | Nie |
| `ImportJobs` | Operacje importu wsadowego | Nie |
| `ImportJobItems` | Dokumenty w ramach ImportJob | Nie |
| `PromptTemplates` | Szablony promptów systemowych | Nie |
| `RagSettings` | Parametry potoku RAG | Nie |
| `AuditLogs` | Dziennik akcji (UserId bez FK — celowo) | Nie |
| `AiModels` | Modele AI (chat/embedding) | Nie |
| `AiModelTypes` | Typy modeli (`chat`, `embedding`) | Nie |
| `SearchIndexes` | Indeksy Azure AI Search (schemat JSON) | Nie |
| `ColorSchemes` | Schematy kolorystyczne UI | Nie |
| `ApplicationSettings` | Ustawienia aplikacji (klucz–wartość) | Nie |

### Widoki

| Widok | Opis |
|---|---|
| `VActiveConversations` | Aktywne konwersacje z ostatnią wiadomością |
| `VImportJobsSummary` | Podsumowanie statusów zadań importu |
| `VSourceDocumentsSummary` | Statystyki indeksowania dokumentów |

### Wartości enum

| Enum | Wartości |
|---|---|
| `MessageRole` | `User=0`, `Assistant=1`, `System=2` |
| `SourceDocumentStatus` | `Pending=0`, `Indexing=1`, `Indexed=2`, `Failed=3`, `Outdated=4` |
| `DocumentUploadStatus` | `AwaitingReview=0`, `Approved=1`, `Rejected=2`, `Indexing=3`, `Indexed=4`, `IndexFailed=5` |
| `ImportJobStatus` | `Pending=0`, `Running=1`, `Completed=2`, `Failed=3`, `PartiallyCompleted=4`, `Cancelled=5` |
| `ImportJobItemStatus` | `Pending=0`, `Processing=1`, `Completed=2`, `Failed=3`, `Skipped=4` |

### Relacje (uproszczony diagram)

```
Roles ──────────────── UserRoles ──── Users ──── UserSettings
                                        │
                                   Conversations
                                        │
                                ConversationMessages
                                        │
                                 MessageSources ──── SourceDocuments ──── DataSources
                                                             │
                                                       ImportJobs ──── ImportJobItems
                                                       (DataSourceId FK)

PromptTemplates   ─── RagSettings (EmbeddingModelId, ChatModelId, SearchIndexId FK)
AuditLogs         (UserId bez FK — celowo)
DocumentUploads   (ReviewedByUserId, UploadedByUserId FK → Users)
```

---

## 11. Frontend — Web.Client

Angular 19 — panel użytkownika (czat RAG), port `4500`.

### Routing

| Ścieżka | Guard | Opis |
|---|---|---|
| `/login` | — | Logowanie |
| `/register` | — | Rejestracja nowego konta |
| `/activate` | — | Aktywacja konta tokenem z emaila |
| `/chat` | `authGuard` | Lista konwersacji + nowy czat |
| `/chat/:id` | `authGuard` | Wątek wybranej konwersacji z RAG |
| `/documents` | `authGuard` | Przesyłanie dokumentów do weryfikacji |
| `/settings` | `authGuard` | Preferencje użytkownika |
| `/` | — | Przekierowanie do `/chat` |

### Struktura aplikacji

```
src/app/
├── core/
│   ├── guards/       — authGuard
│   ├── i18n/         — zasoby internacjonalizacji
│   ├── interceptors/ — auth.interceptor, error.interceptor, locale.interceptor
│   ├── models/       — interfejsy TypeScript (Conversation, Message, DocumentUpload…)
│   ├── services/     — AuthService, ChatService, ConversationService, DocumentService,
│   │                   LocalizationService, ThemeService, UserSettingsService
│   └── store/        — auth.store (signal-based)
├── features/
│   ├── auth/         — login, rejestracja, aktywacja
│   ├── chat/         — interfejs czatu RAG z listą konwersacji
│   ├── documents/    — przesyłanie dokumentów (walidacja, statusy)
│   └── settings/     — preferencje użytkownika
```

### Architektura Angular

- **Standalone Components** — brak `NgModule`
- **Lazy Loading** — każdy ekran ładowany na żądanie (`loadComponent`)
- **`ChangeDetectionStrategy.OnPush`** — we wszystkich komponentach
- **Signal-based State** (`auth.store.ts`) z zapisem w `localStorage`

### HTTP Interceptory

| Interceptor | Działanie |
|---|---|
| `auth.interceptor.ts` | Dodaje `Authorization: Bearer <token>`; przy `401` czyści sesję i przekierowuje na `/login` |
| `error.interceptor.ts` | Centralna obsługa błędów HTTP — wyświetla snackbar (403, 404, 5xx) |
| `locale.interceptor.ts` | Dodaje nagłówek `Accept-Language` na podstawie aktualnej lokalizacji |

### Auth Store (`localStorage`)

| Klucz | Zawartość |
|---|---|
| `rag_access_token` | Token JWT |
| `rag_refresh_token` | Token odświeżający |
| `rag_user_id` | ID użytkownika |
| `rag_email` | Email użytkownika |
| `rag_roles` | Role (JSON) |

---

## 12. Frontend — Web.Admin

Angular 19 — panel administracyjny, port `4501`.

### Routing

| Ścieżka | Guard | Opis |
|---|---|---|
| `/login` | — | Logowanie |
| `/dashboard` | `adminGuard` | Pulpit — status systemu |
| `/document-reviews` | `adminGuard` | Kolejka weryfikacji dokumentów |
| `/document-reviews/:id` | `adminGuard` | Szczegóły dokumentu do weryfikacji |
| `/data-sources` | `adminGuard` | Lista źródeł danych |
| `/data-sources/new` | `adminGuard` | Dodawanie źródła |
| `/data-sources/:id/edit` | `adminGuard` | Edycja źródła |
| `/import-jobs` | `adminGuard` | Lista zadań importu |
| `/import-jobs/:id` | `adminGuard` | Szczegóły zadania importu |
| `/rag-settings` | `adminGuard` | Konfiguracja parametrów RAG |
| `/prompt-templates` | `adminGuard` | Lista szablonów promptów |
| `/prompt-templates/new` | `adminGuard` | Nowy szablon |
| `/prompt-templates/:id/edit` | `adminGuard` | Edycja szablonu |
| `/ai-models` | `adminGuard` | Zarządzanie modelami AI |
| `/ai-models/new` | `adminGuard` | Dodawanie modelu AI |
| `/ai-models/:id/edit` | `adminGuard` | Edycja modelu AI |
| `/search-indexes` | `adminGuard` | Zarządzanie indeksami wyszukiwania |
| `/search-indexes/new` | `adminGuard` | Dodawanie indeksu |
| `/search-indexes/:id/edit` | `adminGuard` | Edycja indeksu |
| `/users` | `adminGuard` | Zarządzanie użytkownikami |
| `/app-settings` | `adminGuard` | Ustawienia aplikacji |
| `/diagnostics` | `adminGuard` | Diagnostyka — health check usług |
| `/` | — | Przekierowanie do `/dashboard` |

### Struktura aplikacji

```
src/app/
├── core/
│   ├── guards/       — adminGuard
│   ├── interceptors/ — auth.interceptor, error.interceptor, locale.interceptor
│   ├── models/       — DataSource, ImportJob, RagSetting, PromptTemplate, AiModel…
│   └── services/     — AdminAuthService (localStorage: admin_token, admin_user)
├── features/
│   ├── auth/             — logowanie
│   ├── dashboard/        — status systemu
│   ├── document-reviews/ — approve/reject dokumentów użytkowników
│   ├── data-sources/     — CRUD źródeł danych
│   ├── import-jobs/      — monitorowanie importu
│   ├── rag-settings/     — chunk size, top-k, modele, temperatura
│   ├── prompt-templates/ — edytor promptów systemowych
│   ├── ai-models/        — modele chat i embedding
│   ├── search-indexes/   — indeksy Azure AI Search
│   ├── users/            — zarządzanie użytkownikami i rolami
│   ├── app-settings/     — ustawienia aplikacji (klucz–wartość)
│   └── diagnostics/      — health check połączeń z usługami
└── layout/               — AdminLayoutComponent z bocznym menu
```

Admin używa **tego samego endpointu logowania** co Web.Client (`POST /api/v1/auth/login`).

### Auth Service (`localStorage`)

| Klucz | Zawartość |
|---|---|
| `admin_token` | Token JWT |
| `admin_user` | Obiekt AdminUser (email, fullName, roles, token, expiresAt) |

---

## 13. Endpointy API

Pełna dokumentacja interaktywna: `http://localhost:7001/swagger`

### Uwierzytelnianie (`/api/v1/auth`)

| Metoda | Ścieżka | Autoryzacja | Opis |
|---|---|---|---|
| `POST` | `/login` | Publiczny | Logowanie — zwraca JWT |
| `POST` | `/register` | Publiczny | Rejestracja + email aktywacyjny |
| `POST` | `/activate` | Publiczny | Aktywacja konta tokenem |
| `POST` | `/logout` | `[Authorize]` | Wylogowanie (po stronie klienta) |
| `POST` | `/refresh` | Publiczny | Odświeżenie tokenu *(stub — HTTP 501)* |
| `GET` | `/supported-cultures` | Publiczny | Lista obsługiwanych kultur (pl, en, de) |

### Konwersacje (`/api/v1/conversations`) — `[Authorize]`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista konwersacji (stronicowanie) |
| `GET` | `/{id}` | Szczegóły z wiadomościami |
| `POST` | `/` | Nowa konwersacja |
| `PATCH` | `/{id}` | Zmiana tytułu |
| `DELETE` | `/{id}` | Usuń (soft delete) |

### Chat (`/api/v1/conversations/{id}/messages`) — `[Authorize]`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `POST` | `/` | Wyślij wiadomość — uruchamia potok RAG |

### Dokumenty użytkownika (`/api/v1/documents`) — `[Authorize]`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista moich dokumentów |
| `POST` | `/` | Prześlij dokument do weryfikacji |

### Ustawienia użytkownika (`/api/v1/user/settings`) — `[Authorize]`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Pobierz ustawienia |
| `PUT` | `/` | Zaktualizuj ustawienia |

### Admin — weryfikacja dokumentów (`/api/v1/admin/document-reviews`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Kolejka dokumentów oczekujących na weryfikację |
| `GET` | `/{id}` | Szczegóły dokumentu |
| `POST` | `/{id}/approve` | Zatwierdź dokument |
| `POST` | `/{id}/reject` | Odrzuć z powodem |

### Admin — źródła danych (`/api/v1/admin/data-sources`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista źródeł |
| `GET` | `/{id}` | Szczegóły |
| `POST` | `/` | Dodaj źródło |
| `PUT` | `/{id}` | Edytuj |
| `DELETE` | `/{id}` | Usuń (soft delete) |

### Admin — import (`/api/v1/admin/import-jobs`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista zadań importu |
| `GET` | `/{id}` | Szczegóły zadania |
| `POST` | `/` | Uruchom import |
| `POST` | `/{id}/cancel` | Anuluj zadanie |

### Admin — konfiguracja RAG (`/api/v1/admin/rag-settings`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Wszystkie konfiguracje |
| `GET` | `/{id}` | Szczegóły |
| `PUT` | `/{id}` | Zaktualizuj parametry |

### Admin — szablony promptów (`/api/v1/admin/prompt-templates`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista szablonów |
| `GET` | `/{id}` | Szczegóły |
| `POST` | `/` | Nowy szablon |
| `PUT` | `/{id}` | Edytuj |
| `DELETE` | `/{id}` | Usuń (nie można usunąć domyślnego) |

### Admin — modele AI (`/api/v1/admin/ai-models`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista modeli |
| `POST` | `/` | Dodaj model |
| `PUT` | `/{id}` | Edytuj |
| `DELETE` | `/{id}` | Usuń |

### Admin — indeksy wyszukiwania (`/api/v1/admin/search-indexes`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista indeksów |
| `GET` | `/{id}` | Szczegóły |
| `POST` | `/` | Utwórz indeks w Azure AI Search |
| `PUT` | `/{id}` | Zaktualizuj / zapisz schemat |
| `DELETE` | `/{id}` | Usuń |

### Admin — użytkownicy (`/api/v1/admin/users`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Lista użytkowników |
| `GET` | `/{id}` | Szczegóły |
| `PUT` | `/{id}` | Edytuj |
| `DELETE` | `/{id}` | Usuń (soft delete) |

### Admin — diagnostyka (`/api/v1/admin/diagnostics`) — `AdminOnly`

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Status połączeń z Azure AI Search, OpenAI, SQL |
| `POST` | `/test` | Test połączeń na żądanie |

---

## 14. Uruchamianie testów

### Testy jednostkowe (.NET)

Test można uruchomić bezpośrednio z Visual Studio -> Test Explorer (wszystkie testy → `Run All Tests`) lub z linii poleceń.

Framework: **xUnit 2.9.3** + **Moq 4.20.72** + **FluentAssertions 8.9.0**

```powershell
cd tests/AzureAISearchRagHybrid.Tests.Unit
dotnet test

# Z raportem pokrycia kodu
1. dotnet test --collect:"XPlat Code Coverage" --results-directory coverage -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile="**/*.g.cs,**/obj/**"
2. reportgenerator -reports:"coverage\*\coverage.cobertura.xml" -targetdir:"coverage\report" -reporttypes:Html -sourcedirs:"..\..\backend" -filefilters:"-*.g.cs;-**/obj/**"
```

### Testy jednostkowe (Angular — Web.Admin)

```powershell
cd frontend/AzureAISearchRagHybrid.Web.Admin
npm test                              # tryb watch (Karma + Jasmine)
ng test --no-watch --code-coverage    # jednorazowo, raport → coverage/
```

### Testy jednostkowe (Angular — Web.Client)

```powershell
cd frontend/AzureAISearchRagHybrid.Web.Client
npm test                              # tryb watch (Karma + Jasmine)
ng test --no-watch --code-coverage    # jednorazowo, raport → coverage/
```

### Testy integracyjne (.NET)

Test można uruchomić bezpośrednio z Visual Studio -> Test Explorer (wszystkie testy → `Run All Tests`) lub z linii poleceń.

Framework: **xUnit 2.9.3** + **FluentAssertions 7.0.0** + **Testcontainers.MsSql 3.10.0**

#### Wymagania

| Wymaganie | Opis |
|-----------|------|
| **Docker Desktop** | Musi działać przed uruchomieniem testów — Testcontainers uruchamia kontener SQL Server (`mcr.microsoft.com/mssql/server`) automatycznie |

#### Uruchamianie

```powershell
cd tests/AzureAISearchRagHybrid.Tests.Integration
dotnet test

# Z raportem pokrycia kodu
1. dotnet test --collect:"XPlat Code Coverage" --results-directory coverage -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile="**/*.g.cs,**/obj/**"
2. reportgenerator -reports:"coverage\*\coverage.cobertura.xml" -targetdir:"coverage\report" -reporttypes:Html -sourcedirs:"..\..\backend" -filefilters:"-*.g.cs;-**/obj/**"
```

> Przy pierwszym uruchomieniu Docker pobierze obraz SQL Server (~1,5 GB). Kolejne uruchomienia korzystają z lokalnego cache obrazu i są znacznie szybsze.

#### Jak to działa

1. **Uruchomienie kontenera** — `DatabaseFixture` (xUnit `ICollectionFixture`) startuje kontener SQL Server przez Testcontainers. Kontener istnieje przez cały czas wykonywania zestawu testów i jest usuwany po ich zakończeniu.

2. **Wdrożenie schematu** — `DacServices.Deploy()` (Microsoft.SqlServer.DacFx) wdraża DACPAC do bazy `IntegrationTests`, tworząc pełny schemat (tabele, widoki, indeksy, klucze obce).

3. **Zasilanie danymi** — z katalogu `Scripts/Versions/` wybierany jest najnowszy plik `*_Data_*.sql` (sortowanie po numerze wersji w nazwie pliku). Nagłówek SQLCMD jest pomijany — wykonywana jest tylko treść od `BEGIN TRANSACTION`.

4. **Izolacja testów** — każda klasa testowa dziedziczy `RepositoryTestBase`, który w `InitializeAsync()` otwiera transakcję bazodanową, a w `DisposeAsync()` wywołuje `ROLLBACK`. Testy nie nadpisują nawzajem swoich danych i nie wymagają czyszczenia bazy między przebiegami.

---

## 15. Azure AI Search — przykładowe zapytania diagnostyczne

Zapytania dla **Search Explorer** w Azure Portal (zakładka **JSON view**, indeks: `rag-documents`).

### Pełnotekstowe

```json
{
  "search": "procedura wdrożenia na produkcję",
  "queryType": "full",
  "searchFields": "title,content,tags",
  "select": "id,sourceDocumentId,title,category,sourceType,tags,chunkIndex",
  "highlight": "content",
  "highlightPreTag": "**",
  "highlightPostTag": "**",
  "top": 5
}
```

### Diagnoza — wszystkie dokumenty w indeksie

```json
{
  "search": "*",
  "select": "id,sourceDocumentId,title,category,sourceType,chunkIndex,isActive",
  "orderby": "sourceDocumentId asc, chunkIndex asc",
  "top": 50
}
```

Więcej przykładów (semantyczne, fuzzy, filtrowanie po kategorii, facety, boosting): [`docs/azure-search-explorer-queries.md`](docs/azure-search-explorer-queries.md)
