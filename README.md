# PZU DocIntel

System pozyskiwania metadanych z dokumentów (klasyfikacja typu → ekstrakcja JSON wg schematu).

## Stack (etap 1 — konfiguracja)

- **ASP.NET Core 8 Web API** — konfiguracja typów dokumentów i schematów JSON
- **Angular 19** — panel admina
- **SQL Server Express** — baza konfiguracji

Procesor kolejki dokumentów (AWS Bedrock itd.) dojdzie w kolejnym etapie.

## Struktura

```
PzuDocIntel.sln
src/
  PzuDocIntel.Api/             # Web API + Swagger
  PzuDocIntel.Domain/          # Encje (DocumentType, DocumentSchema)
  PzuDocIntel.Infrastructure/  # EF Core + SQL Server
client/
  admin/                       # Angular SPA
```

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

Przy starcie API w trybie Development migracje EF Core tworzą bazę `PzuDocIntel` automatycznie.

### 2. API + Angular (jednym startem)

```powershell
cd src/PzuDocIntel.Api
dotnet run --launch-profile http
```

Przy starcie API **SpaProxy** sam uruchamia `npm start` w `client/admin`.

- Admin (przez proxy API): http://localhost:5065  
- Angular bezpośrednio: http://localhost:4200  
- Swagger: http://localhost:5065/swagger  

Pierwsze uruchomienie może potrwać dłużej (start Node + `ng serve`).

### 3. Sam Angular (opcjonalnie)

```powershell
cd client/admin
npm install
npm start
```

## Co już działa

- CRUD typów dokumentów
- Import typu ze schematu JSON (plik lub wklejony tekst)
- Wersjonowany schemat JSON wyniku ekstrakcji
- Pole wskazówek klasyfikacji (pod przyszły krok AI)
- Panel Angular do tworzenia i edycji definicji

## Visual Studio

1. Otwórz `PzuDocIntel.sln`
2. Ustaw `PzuDocIntel.Api` jako projekt startowy
3. Profil: **http**
4. F5 / Ctrl+F5 — wystartuje API **i** Angular (SpaProxy)
5. Przeglądarka powinna otworzyć http://localhost:5065 (UI admina)
