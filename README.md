# PZU DocIntel

System pozyskiwania metadanych z dokumentów (klasyfikacja typu → ekstrakcja JSON wg schematu).

## Stack (etap fundamentu)

- **ASP.NET Core 8 Web API** — projekty, membership, typy dokumentów i schematy JSON
- **Angular 19** — panel z kontekstem projektu i przełącznikiem trybu pracy
- **SQL Server Express** — baza konfiguracji (później także kolejka zadań)

Kolejka dokumentów, worker (Textract/Bedrock) i HITL dojdą w kolejnych etapach.

## Struktura

```
PzuDocIntel.sln
src/
  PzuDocIntel.Api/             # Web API + Swagger + Dev identity stub
  PzuDocIntel.Domain/          # Project, User, Membership, DocumentType, DocumentSchema
  PzuDocIntel.Infrastructure/  # EF Core + SQL Server
client/
  admin/                       # Angular SPA
```

## Model izolacji

- **Projekt** — nadrzędny kontekst: typy dokumentów, schematy i membership są scoped do `ProjectId`
- **Role bazowe (flagi):** Administrator, Projektant (Designer), Weryfikator (Verifier)
- **Tryb pracy (UI):** przełącznik w top barze filtruje nawigację; nie miesza sandboxa projektanta z kolejką weryfikacji

W Development seeduje się użytkownik `admin@docintel.local` oraz projekt `DEFAULT` z pełnymi rolami.

## Wymagania na Windows

- Visual Studio 2022 (workload ASP.NET / web)
- .NET 8 SDK
- Node.js 20+
- SQL Server Express (instancja `.\SQLEXPRESS`)

## Uruchomienie lokalne

### 1. Baza

Connection string (domyślny):

```
Server=.\SQLEXPRESS;Database=PzuDocIntel;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

Przy starcie API w trybie Development migracje EF Core tworzą/aktualizują bazę `PzuDocIntel` automatycznie.

### 2. API + Angular (jednym startem)

```powershell
cd src/PzuDocIntel.Api
dotnet run --launch-profile http
```

Przy starcie API **SpaProxy** sam uruchamia `npm start` w `client/admin`.

- Admin (przez proxy API): http://localhost:5065  
- Angular bezpośrednio: http://localhost:4200  
- Swagger: http://localhost:5065/swagger  

### 3. Sam Angular (opcjonalnie)

```powershell
cd client/admin
npm install
npm start
```

## Co już działa

- Izolacja projektów + membership z kompozycją ról
- Sesja Dev (`GET /api/session`) i CRUD projektów
- CRUD typów dokumentów **w obrębie projektu**
- Import typu ze schematu JSON (plik lub wklejony tekst)
- Wersjonowany schemat JSON + unikalny indeks „jeden current”
- Layout: top bar (projekt + context switcher) + boczne menu zależne od trybu
- Placeholdery trybów Weryfikator / Administrator

## Visual Studio

1. Otwórz `PzuDocIntel.sln`
2. Ustaw `PzuDocIntel.Api` jako projekt startowy
3. Profil: **http**
4. F5 / Ctrl+F5 — wystartuje API **i** Angular (SpaProxy)
5. Przeglądarka powinna otworzyć http://localhost:5065 (UI admina)
