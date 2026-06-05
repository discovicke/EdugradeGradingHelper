# Bedömningsverktyg

Ett webbaserat verktyg som förenklar dokumentation och bedömning vid beredskapsutbildningar.
Applikationen är framtagen för Johan Delin och ersätter manuell hantering av foton, anteckningar
och bedömningar med ett mobilanpassat webbgränssnitt.

## Vad gör applikationen?

- Skapa utbildningstillfällen med grupper och deltagare genom att användaren skapar en egen mappstruktur
- Ta anteckningar, foton och ljudinspelningar kopplat till utbildningar, grupper eller deltagare
- Visa en sammanställd vy per deltagare
- Förenkla rapportering till Credding (OCN)

## Teknik

| Lager     | Teknik                                    |
|-----------|-------------------------------------------|
| Backend   | ASP.NET Core (Minimal API)                |
| Frontend  | Angular                                   |
| Databas   | SQLite (Entity Framework Core)            |
| API-dok   | Scalar (OpenAPI, utvecklingsläge)         |

## Kom igång

### Förutsättningar

- Node.js 22+
- .NET 10 SDK
- npm

### Köra lokalt (utveckling)

```bash
# Klona repot
git clone <repo-url>
cd net25-kurs-5-projekt-net25-agile-grupp1

# Installera beroenden
npm install
npm install --prefix Client

# Starta server och klient samtidigt
npm run dev
```

Applikationen finns sedan på `http://localhost:4200`. API:et finns på `http://localhost:5064/api`
och API-dokumentation (Scalar) på `http://localhost:5064/scalar/v1`.

### Köra endast server eller klient

```bash
npm run server   # Endast backend på http://localhost:5064
npm run client   # Endast frontend på http://localhost:4200
```

### Databas och migrationer

Applikationen använder SQLite och Entity Framework Core med migrationer. När du startar appen
körs alla ej applicerade migrationer automatiskt (`db.Database.Migrate()`).

**Skapa en ny migration efter ändring i databasmodellerna:**

```bash
dotnet ef migrations add <BeskrivandeNamn>
```

Kör från `Server/`-katalogen. Migrationen skapas i `Server/Migrations/` och versionhanteras.

## Deployment

### Docker (rekommenderas)

```bash
docker compose up --build
```

Applikationen nås sedan på `http://localhost:8080`.

### Manuell deployment

1. Bygg Angular-appen:

   ```bash
   npm run build --prefix Client
   ```

2. Kopiera Angular-bygget till serverns wwwroot:

   ```bash
   cp -r Client/dist/Client/browser/* Server/wwwroot/
   ```

3. Publicera .NET-appen:

   ```bash
   dotnet publish Server/Server.csproj -c Release -o ./publish
   ```

4. Kör applikationen från publish-katalogen:

   ```bash
   cd publish && dotnet Server.dll
   ```

Servern lyssnar då på `http://localhost:5000`.

## API-dokumentation

I utvecklingsläge finns API-dokumentation via Scalar på `http://localhost:5064/scalar/v1`.

## Utvecklingsteamet

| Roll          | Person                                                                                             |
|---------------|----------------------------------------------------------------------------------------------------|
| Kund          | Johan Delin                                                                                        |
| Produktägare  | Oscar Marcusson                                                                                    |
| Scrum Master  | Viktor Johansson (v.21) / Marcus Löf (v.22) / Linus Lönn (v.23)                                    |
| Utvecklare    | André Pontén, Astrid Skoglund, Christian Gennari, Linus Lönn, Marcus Löf, Mathilda Elfström, Viktor Johansson |

## Dokumentation

- [Projektbeskrivning](docs/spec/projektbeskrivning.md) – bakgrund, mål och scope
- [Processbeskrivning](docs/spec/processbeskrivning.md) – nuvarande arbetsprocess
- [Specifikation](docs/spec/spec.md) – grundspecifikation och MVP
- [Begreppslista](docs/begreppslista.md) – förklaring av begrepp
- [Mötesanteckningar](docs/mötesanteckningar.md) – sammanställning av möten
