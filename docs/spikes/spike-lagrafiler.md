# Lagring av filer

## Inspelning av röst (Speech-to-text)

Ljudinspelning kan vi använda oss av webbläsarens inbygda **MediaRecorder API** direkt i *Angular-Service* då¨kan vi spela in från mikrofonen och spara ner ljudet som en `.webm` eller `.mp3` blob lokalt och sedan skicka den till backend.



- `Frontend-lösning` användning av webbläsarens inbyggda `Web Speech API`  som kallas SpeechRecognition. Det omvandlar tal till text i realtid dirket i mobilen medans användaren pratar utan att belasta backenden.

- `Backend-Lösning` Skicka ljudfilen till backend en och låta **ASP.NET Core** skicka den vidare till ett AI-bibliotek som retunerar en text. 

## Lagring av data i offline läge

#### IndexedDB

`npm install dexie` - för att installera biblioteket.

Hur man kopplar dexie DB till angular projekt -  [Get started with Dexie in Angular | Dexie.js Documentation - Offline-First Database | Dexie.js - Offline-First Database for JavaScript]( https://dexie.org/docs/Tutorial/Angular)

Dokumentation för Dexie - [Dexie.js Documentation - Complete Guide to IndexedDB &amp; Offline-First Development | Dexie.js - Offline-First Database for JavaScript](https://dexie.org/docs)

IndexedDB är en forntend db som lagrar datan lokalt tills uppkoppling finns via ett wrapper-bibliotek *Dexie.js*). Den är även gratis att använda fungera ungefär lika som cache-minne och lagrar data medan mobilen är offline. 

`IndexedDB` har tillåtelse att lagra 50% av användarens mobil lagring.

När användaren får internet igen så loopar vi igenom och synkar kön med lagrad data från frontend till backend med hjälp av Angulars inbyggda `HttpClient` för att prata med Minimal API och sedan rensar vi datan från frontend för att inte ta upp mobilen lagring .

Enligt AI så är det branschen standard att ha en databas för frontend och en för backend när det kommer till att lagra data när uppkoppling saknas. 



#### **Localstorage**  är inte ett alternativ då det finns en max gräns på 5 MB lagring.



Enligt branschstandard är det bäst att ha en två-delad databas och *IndexedDB*  den **enda** inbyggda databasen i webbläsaren som kan lagra råa filer som *blob* och får tillgång till att använda GB från telefonens lagringsutrymme i offlineläge.



#### Det finns tre anledningar till att ha en två-delad databasstruktur.

1.  **Löser webbläsarens begränsningar**  
   
   Eftersom **localstorage** inte klarar av mer än 5 MB.

2. Optimistic UI (Blixtsnabbt gränssnitt)
   
   Genom att spara i frontend-databasen först kan appen göra vad man kallar för en *optimistisk uppdatering* av gränssnittet.
   
   - Snabbare uppladdning för användaren som sparar bilderna direkt.  inge väntande på någon mol
   
   - Appen stänger direkt ner rutan och visar den nya div-boxen i tidslinjen. användaren kan jobba vidare direkt, och appen sköter uppladdningen till backend i bakgrunden när den kan.

3. Arkitekturen blir "Löst kopplad

Eftersom frontend sköter sin egen offline-logik via sin databas, och backend sköter sitt via sin databas, så är de helt oberoende av varandra. Det är blandannat denna lösning som spotify och google Drive använder för deras offline lösningar.







### Jämförelse: Moln vs. Lokal hosting (Server-sidan)

Beroende på om vi ska hosta applikationen lokalt eller i molnet har vi två olika spår för hur filerna slutgiltigt sparas på servern:

#### Alternativ A: Lokal hosting (Hosta appen på en egen server/dator)

- **Hur filer lagras:** Text lagras i en lokal databas (t.ex. PostgreSQL eller SQLite). Mediefiler (bilder/ljud) sparas direkt på serverns **lokala disk** i en dedikerad mapp (t.ex. `wwwroot/uploads`). Databasen lagrar då bara en sträng med filsökvägen (t.ex. `/uploads/bild123.jpg`).

- **Fördelar:** * Helt gratis (inga månadskostnader för lagring).
  
  - Enkelt att sätta upp under utvecklingen.
  
  - Full kontroll över datan.

- **Nackdelar:** * Serverns hårddisk kan bli full över tid.
  
  - Svårare att skala upp om fler skolor/utbildare ska använda systemet samtidigt.

#### Alternativ B: Molnhosting (Hosta i Azure/AWS)

- **Hur filer lagras:** Text lagras i en molndatabas (t.ex. Azure SQL). Mediefiler strömmas upp och lagras i **Azure Blob Storage** (eller AWS S3). Databasen sparar då den unika URL-länken till filen (t.ex. `https://storage.blob.core.windows.net/...`).

- **Fördelar:**
  
  - Hög driftsäkerhet och automatisk backup.
  
  - Skalar oändligt (Azure Blob Storage blir aldrig "fullt").
  
  - Snabb laddningstid för användaren då molntjänster är optimerade för att strömma media.

- **Nackdelar:**
  
  - Löpande kostnader (pay-as-you-go) baserat på hur mycket data användaren laddar upp.
