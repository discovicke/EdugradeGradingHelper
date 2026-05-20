# Undersökning: Databaslösning & Offline-stöd i produktion (Issue #13)

## Bakgrund
Syftet med denna spike är att ta fram underlag för vilken databaslösning vi ska använda i produktion. Kravet är att vi ska klara offline-stöd för Android, och att vi inte får måla in oss i ett hörn gällande var vårt backend-API hostas när systemet driftsätts. För att klara detta behöver vi utvärdera produktionslagring i två separata lager. Dvs både på telefonen och på servern.

---

## 1. Lagring på telefonen (Frontend)
Eftersom vi bygger i Angular har vi inte automatisk tillgång till telefonens native-databaser. För att klara kravet på offline-stöd i produktion behöver vi paketera appen i ett **Capacitor**-skal.

### Lösning att diskutera: SQLite via Capacitor (`@capacitor-community/sqlite`)
* **Bakgrund:** Webbläsarens inbyggda lagring (IndexedDB) är instabil och passar ej för en produktionsapp som ev ska hantera stora mängder data över tid. ``Capacitor`` ger oss möjligheten att använda en riktig SQLite-databas i operativsystemet på mobila enheter.
* **Fördelar:** 
  * Äkta relationsdatabas lokalt i klienten. 
  * Datan ligger säkert lagrad i telefonens filsystem tills nätverket kommer tillbaka, vilket gör systemet väldigt pålitligt i fält.
* **Nackdelar:** 
  * Skapar en mer komplex deployment-process för klienten, eftersom vi måste bygga och distribuera en riktig Android-app istället för att enbart publicera en webbsida.

---

## 2. Serverdatabasen (ASP.NET Core API)
När datan synkas upp från fältet behöver API:et en databas i produktion. Eftersom "flexibilitet" är ett acceptanskriterium måste vi jämföra hur de olika alternativen fungerar i drift, beroende på var kunden vill hosta lösningen.

### PostgreSQL
* **Bakgrund:** Branschstandarden för open-source relationsdatabaser. Ger maximal flexibilitet eftersom den fungerar exakt lika bra oavsett om produktion ligger på en egen server eller i molnet.
* **Fördelar:**
  * Helt licensfri. Vi låser inte fast oss vid en leverantör.
  * Hanterar stora datamängder och hög samtidig belastning utan problem.
  * Extremt stort utbud av hosting-alternativ (ex AWS, Azure, Supabase, Render).
* **Nackdelar:**
  * Om den hostas på en egen server kräver den kontinuerligt driftunderhåll (backuper, säkerhetsuppdateringar, övervakning) jämfört med en komplett driftad molntjänst.

### Azure SQL
* **Bakgrund:** Microsofts Platform as a Service-tjänst. Det mest naturliga valet om produktionsmiljön ska ligga i Azure.
* **Fördelar:**
  * Sömlös integration i produktionsmiljöer som använder ASP.NET Core och Azure App Service.
  * Kräver noll serverunderhåll. Backuper, patchning och skalning sköts helt automatiskt av plattformen.
  * Garanterad drifttid ingår som standard i tjänsten
* **Nackdelar:**
  * Låser produktionsmiljön ganska hårt till Microsofts ekosystem och det blir krångligt om man vill byta leverantör i framtiden.
  * Molnkostnaden. Priset drar snabbt iväg om vi behöver skala upp prestandan.

### SQLite (som serverdatabas)
* **Bakgrund:** En minimalistisk, filbaserad lösning där hela databasen utgörs av en enda .db-fil som lagras lokalt på produktionsserverns filsystem.
* **Fördelar:**
  * Noll driftkostnad för själva databasmotorn och kräver ingen nätverkskonfiguration.
  * Kan vara ett rimligt alternativ *endast* om produktionsmiljön ska vara helt isolerad (exempelvis om systemet hostas på en enda, nedlåst dator internt på ett kontor).
* **Nackdelar:**
  * Vid skrivoperationer låses hela databasfilen, vilket skapar en kritisk flaskhals i produktionsmiljöer om flera enheter synkroniserar mot API:et samtidigt. Denna brist på skalbarhet gör lösningen direkt olämplig för en molnbaserad backend om flera användare ska använda tjänsten i framtiden.

---

## Inför vårt beslut: Abstraktion via EF Core
För att bocka av kravet att "inte bygga in oss i ett hörn" bör vi diskutera hur **Entity Framework Core** löser flexibiliteten åt oss. 

Oavsett vilken serverdatabas vi väljer att rulla ut i produktion initialt, abstraherar EF Core bort databasmotorn. Det betyder att kunden kan välja att driftsätta systemet med PostgreSQL idag, och om de om två år vill migrera över hela produktionen till Azure SQL kan vi göra det genom att enbart byta ett NuGet-paket. Vår applikationskod och våra databasfrågor förblir orörda.

**Källor:**
* [Capacitor SQLite Plugin Docs](https://github.com/capacitor-community/sqlite)
* [EF Core Database Providers (Microsoft Learn)](https://learn.microsoft.com/en-us/ef/core/providers/)
* [When to use SQLite (SQLite.org)](https://www.sqlite.org/whentouse.html)
* [About PostgreSQL (PostgreSQL.org)](https://www.postgresql.org/about/)
* [EF Core Database Providers (Microsoft Learn)](https://learn.microsoft.com/en-us/ef/core/providers/)
* [What is Azure SQL Database? (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/azure-sql/database/sql-database-paas-overview)
