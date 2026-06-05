# Mötesanteckningar

Det här är ett levande dokument där vi samlar frågor till kund och produktägare, samt anteckningar från standups och
retros. Målet är att hålla en gemensam bild av hur arbetet fortskrider och hur vi tar oss framåt.

**Kund:** Johan Delin, Edugrade

**Produktägare:** Oscar Marcusson

---

## Sprint 1

**Scrum master:** Viktor Johansson

### Frågor till Johan

- Hur ser datan du exporterar från Credding/OCN ut?
    - Är det Excel-ark, CSV eller något annat format?
- Vilka uppgifter behöver du spara per deltagare?
    - Hur länge behöver informationen sparas efter ett avslutat kurstillfälle?
    - Hur vill du skilja på deltagare med samma namn?

### Sammanställning av möte med Johan 20026-05-18 - arbetsprocessflödesförtydliganden och Q & A

**Kurser:** Johan har ofta flera grupper igång samtidigt, samt uppföljande träffar med tidigare grupper efter vissa
tidsintervall. Kursernas upplägg ser olika ut - ibland har han bara kurs-grupp-individ-nivå, ibland finns olika roller (
t ex arbetsledare, deltagare) och han kan önska annan mappstruktur. Det är i nuläget alltid max 12 personer per kurs,
oavsett utbildningstyp.

**Noteringar idag:** Johan skriver i princip alla anteckningar, minnesstöd för vem som är vem, checkar av om personer
lämnat in uppgifter etc med papper och penna på deltagarlistan han skrivit ut från Credding.

**Uppkoppling:** I Ängelholm har han ingen uppkoppling. På rikstäckande övningar ofta dålig uppkoppling.

**Deltagarinformation** som finns vid registrering av deltagande: Förnamn, efternamn, företag, e-post, telefonnummer.

**Mappstruktur idag lokalt:** År - typ av utbildning - kursnamn - individ

#### Önskemål från Johan:

- Tillgång till både pågående och tidigare kurser i appen. Vill kunna se vilka kurser som är aktiva och inte - "
  grönmarkerat".
- Sökfunktion
- (skräddarsydda) Checklistor som han kan koppla dels till en individ och dels till en grupp.
- Flexibel mappstruktur med olika djup beroende på utbildning.
- Ska kunna kommentera både individer, grupper och kurs.
- Ska kunna lägga till bilder både för individer, grupper och kurs.
- Vill gärna kunna ladda ner en zip med allt som rör kursen till sin dator för att lätt kunna bifoga filer till
  Credding-formulären.
- Problem att snabbt kunna hitta information om en deltagare (telefon/mail etc) om någon saknas på middag
- Kunna ta ett gruppfoto i början av kursen, på något sätt notera vem som är vem i appen för att underlätta att koppla
  ihop namn med ansikte
- Önskar få hjälp att se om allt är ibockat när man skickar iväg formulär i Credding. Idag uppdagas fel av intern/extern
  kvalitetsgranskare.
- Vill att appen ska funka på mobil, padda och dator.
- Hade varit nice om han haft QR-kod direkt i appen som deltagarna kan skanna av för att komma till frågeformulär. I
  nuläget skriver han ut QR-kod på papper.

### Frågor till Oscar

### Standups

#### Tisdag (2026-05-19)

| Person            | Gjorde igår                          | Gör idag                                       | Blockers     |
|-------------------|--------------------------------------|------------------------------------------------|--------------|
| André Pontén      | Initierade Angular-projektet         | Frontend - Textanteckningar                    | Mockuplappen |
| Astrid Skoglund   | Skrev dokumentation från möten       | Frontend - Kortlistvy                          | Mockuplappen |
| Christian Gennari | Initierade ASP.NET & Angular         | Backend - Konfigurera Scalar                   | -            |
| Linus Lönn        | Mockup-design                        | Göra klart mockupdesign, sedan Kortlistvyn     | -            |
| Marcus Löf        | Startade inte upp arbete pga sjukdom | Frontend - Textanteckningar                    | Mockuplappen |
| Mathilda Elfström | Mockup-design                        | Göra klart mockupdesign, sedan Kortkomponenten | -            |
| Viktor Johansson  | Mockup-design                        | Göra klart mockupdesign, sedan Kortkomponenten | -            |

#### Onsdag (2026-05-20)

| Person            | Gjorde igår                                                        | Gör idag                | Blockers     |
|-------------------|--------------------------------------------------------------------|-------------------------|--------------|
| André Pontén      | Inputfältet för anteckningar                                       | Kolla på databaslösning | -            |
| Astrid Skoglund   | Konfiguration i backend, kortlistvyn i frontend                    | Kameraintegration       | -            |
| Christian Gennari | Konfiguration i backend, databaslösning, skapade QuickAction-menyn | Databaslösning          | -            |
| Linus Lönn        | Mockdesign, kortlistvyn i frontend                                 | Kameraintegration       | -            |
| Marcus Löf        | Inputfält för anteckningar                                         | Hur man lagrar filer    | -            |
| Mathilda Elfström | Mockdesign, kortkomponten                                          | Kortkomponent           | -            |
| Viktor Johansson  | Mockdesign, QuickAction-meny                                       | Kortkomponent           | Skapa mappar |

#### Torsdag (2026-05-21)

| Person            | Gjorde igår                                                         | Gör idag                                             | Blockers   |
|-------------------|---------------------------------------------------------------------|------------------------------------------------------|------------|
| André Pontén      | Spike om databas & offlinestöd, skapade databasen                   | CRUD                                                 | -          |
| Astrid Skoglund   | Kameraintegration, skapa mapp, importerade kort till listan         | Redigera mapp UI                                     | Viktors PR |
| Christian Gennari | Spike om databas & offlinestöd, började skapa databasen             | CRUD                                                 | -          |
| Linus Lönn        | Kameraintegration, skapa mapp fungerar, skrev issues                | Code review, skapa mapp-bugg                         | Viktors PR |
| Marcus Löf        | Spike om lagra filer, började skapa databasen                       | Databas & CRUD                                       | -          |
| Mathilda Elfström | Färdig med kortkomponenten, importerade kort till listan            | Redigera mapp UI                                     | Viktors PR |
| Viktor Johansson  | Färdig med kortkomponenten, jag skrev issues och städade i frontend | Kommentar > kort ska implementeras, stöd till övriga | Viktors PR |

#### Fredag (2026-05-22)

| Person            | Gjorde igår                                                            | Gör idag | Blockers |
|-------------------|------------------------------------------------------------------------|----------|----------|
| André Pontén      | Diskuterat backend, endpoints för CRUD, skrev issues                   | Möte x2  | -        |
| Astrid Skoglund   | Redigera & radera mappar, bugfix, skrev issues                         | Möte x2  | -        |
| Christian Gennari | Diskuterat backend, endpoints för CRUD, skrev issues                   | Möte x2  | -        |
| Linus Lönn        | Bugfix för mappar, flytta QA-knappen, ändrade utseende i applikationen | Möte x2  | -        |
| Marcus Löf        | Diskuterat backend, endpoints för CRUD, skrev issues                   | Möte x2  | -        |
| Mathilda Elfström | Redigera & radera mappar, ändrat utseende i applikationen              | Möte x2  | -        |
| Viktor Johansson  | Importerade text-note till main-view, och genererade rätt komponent    | Möte x2  | -        |

### Demo med Johan

### Demo - anteckningar med synpunkter från kund/produktägare
- Mallfunktion för checklistor för att inte behöva skapa om checklistor för varje kurs/grupp
- Kommentarsfunktion i checklista - om något inte är helt klart för en punkt t ex att en deltagare inte är godkänd på ett moment
- Startsida med QR-kod, mappstruktur för huvudmappar, checklistor ev önskas
- Viktigt med någon form av markering - stjärna, bock, färgmarkering för att se vilka grupper/personer/kurser som är klara (grön/gul/röd?)
- Speciellt sammanställningsläge för filerna inför registrering i Credding - tex bilder via zip och samla kommentarer för att klipp-klistra
- Utseendemässigt ser det ok ut - ska vara enkelt att navigera bara
- Större storlek på kommentarinnehåll i filkortet och möjlighet att kunna redigera en kommentar
- Hade kunnat vara bra att kunna skapa en struktur för en grupp med mappar etc och ge en konsult tillgång till det

### Retro

**Agenda / Att tänka på**

* Tydliga scopes för sprint 2 och sprint 3 så att vi inte får en shitshow sista veckan pga dålig planering.
* Code Review innan man tar en ny lapp så inte PR hänger efter.
* Bättre beskrivningar med exempel och bilder, vilket underlättar förväntan och tydlighet för arbetet som ska göras när
  man tar en lapp eller läser en PR.
* Diskutera mera på gruppnivå för att sprida kunskap och ta bättre beslut - hur "scrum" är det dock?

**Vad gick bra?**  
**Samarbete och stämning** var en genomgående styrka. Gruppen beskriver en hjälpsam, varm atmosfär där alla blir hörda
och ingen tvekar att be om hjälp när man kört fast. Tilliten i gruppen lyfts som en av de starkaste egenskaperna.  
**Parprogrammering** fungerade särskilt bra för komplexa uppgifter. Att fler fick ge input på större beslut ökade
kvaliteten och minskade merge-konflikter tack vare bra löpande kommunikation.  
**Scrum master och struktur fick beröm**. Möten, anteckningar och dokumentstruktur höll hög klass. Viktor lyfts fram
för ett moget och lösningsorienterat ledarskap och undvek att skylla på de agila arbetsmetoderna när arbetet krånglade.
<details>
<summary> Visa alla svar </summary>

* Bra fördelade grupper.
* Parprogrammeringen fungerade bra.
* Parfördelningen var jämn sett till kunskapsnyttjande, bra mix av olika kompetenser.
* Inte många merge-konflikter, bra kommunikation i gruppen.
* Bra diskussioner, ökar förståelse för alla.
* Bra scrum master.
* Bra fördelning av lappar, lapparna var inte för svåra och det fanns lappar för alla.
* Det var bra spridning på svåra och lätta lappar vilket gjorde hela gruppen självgående i stora drag.
* Superbra med parprogrammering för lappar som kräver mer av "större" beslut. Blev tydligare och mer kvalitetssäkrat när
  fler personer får komma med input.
* Jobba i par gick bra.
* Duktiga på att sprida kunskap.
* Attityden i gruppen var bra, alla hjälpte varandra och det var en bra stämning.
* Skönt att alla tar ansvar och att vi kan lita på varandra. Om en person fastnar så vet man att den vågar fråga om
  hjälp, samtidigt som den personen kan förutsätta att den kommer få hjälp. Det är en enorm styrka i den här gruppen!
* Bra uppdelning på arbetsflödet med parprogrammering.
* Bra mängd lappar för en första sprint.
* Bra stämning i gruppen och alla blir hörda.
* Superbra möten - och anteckings/doc-struktur. Lätt att hitta, tydligt att kolla vid behov. Bra jobbat av scrum master.
* Det har varit bra att det varit hjälpsam stämning även från personer som inte jobbat med just "min" lapp. Har fått bra
  stöd vid frågor och krångel.
* Bra struktur från scrum master.
* Bra samarbete i gruppen.
* Bra code reviews med frågor och inputs vid oklarheter eller vid behov av förtydligande.
* Viktor har varit vuxen och mogen i sitt scrum ledande, tagit tag i problem istället för att klaga och skylla på det
  agila arbetssättet.
* Alla i gruppen har varit mogna och ansvarstagande vilket leder till en tillit som är skön att luta sig mot.

</details>


**Vad gick mindre bra?**
<details>
<summary> Visa alla svar </summary>

* Vi misstolkade kundens behov av offlinestöd vilket orsakade mycket lagd tid på undersökning av hur man ska
  implementera det.
* Otur att Marcus var sjuk i starten av projektet, men han gjorde bra ifrån sig trots det.
* Fler diskussioner i grupp generellt. Ger alla i teamet en större bild av projektet och kunskapen om hur det ska
  fungera.
* Lite mer variation i smågrupperna.
* Vi bör prata om helhetslösningar och flöden innan vi bryter ner det till små aspekter/moduler.
* Rent generellt en top-to-bottom-process _teoretiskt_ så att man kan härleda vad som behövs istället för att ha massa
  egna gissningar var för sig.

> "Jag tycker mer om en arbetsfördelning där man jobbar eter ansvarsområde och inte sitter i olika småmoment."

* Issue blev större än vad vi hade tänkt. Vi löste det genom att bryta ut det till fler issues.
* Bättre förhållande mellan issues - _vad blockar vad?_ Någon form av tidslinje som stöd?
* Bättre att dela upp vissa lappar till flera då dom blir för stor.
* Tänka på att göra övertydliga lappar kan underlätta om man kan.
* Hade varit bra med mer delajerade specar i issues - ibland tar det tid att förstå vad som föräntas och jag behöver
  fråga den som skrev lappen. Guld med bilder och exempel!
* Bättre issuestruktur - vad blockar vad?
* Bättre issuebeskrivningar för att veta vad som förväntas
* Bättre tidsplanering på issues
* Se till så att teamstorleken på lappar stämmer överens med att vi är sju stycken, ibland blev folk sysslolösa då de
  flesta lappar var parprogrammering.
* Bättre på logikluckor mellan issues så vi undviker att ha hängande issues som inte går att lösa i slutet av sprinten.
</details>

**Vad förbättrar vi till nästa sprint?**

1. **Planera utefter en tidslinje.**  
   Vi ska undvika logikluckor som gjorde att issues inte gick att stänga i första sprinten. Vi gör det genom att skapa
   en tidslinje från
   var vi är idag och sätta ett slutmål för nästa sprint, sedan planera lapparna som behövs i sprinten för att nå dit.

2. **Bättre specar på vad som gjorts och vad som ska göras.**  
   Vi ska skriva bättre beskrivningar, med bilder & exempel i både issues, PR samt kommentera i kod.

> Detta för att bättre sprida kunskap på en högre nivå än att behöva läsa koden för att få en översikt.

3. **Skriv din PR -> Code Review -> Ta ny lapp.**  
   Efter att ha skrivit sin PR efter avslutad issue så ska vi code reviewa öppna PR innan vi tar nya issues, vi vill
   undvika att PR ligger öppna hela dagar och ha en uppdaterad kodbas så mycket som möjligt.

Viktor tackar för sig och önskar lycka till inför följande sprintar, och Linus tar över som scrum master.


---

## Sprint 2

**Scrum master:** Marcus Löf

### Sprintplanering
Planerat upp sprint 2, vi har plockat från backlog och lagt in i aktuell sprint där vi satt labels och milestone på det vi tror att vi hinner på sprint 2, räknat på ca 190 timmar arbetstid. 
#### Måndag (2026-05-25)
sprintplanering plockat lappar från backlog samt gjort en tidsline för att se arbetsflöde och vilka lappar som har kopplingar till varandra. 
### Frågor till Johan

### Frågor till Oscar

### Standups

#### Tisdag (2026-05-26)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |folderservice| Kodreview innan ny lapp| påbörjat ej hunnit klart.|
| Astrid Skoglund   |snabbkommentar lapp, flyttat kamera ikon, searchbar| spike röst/til text, checklista| promblem med styling pico.|
| Christian Gennari |fileservice / ladda upp fil| kolla igenom fileservice så koden stämmer.|--|
| Linus Lönn        |fileservice| skriva klart fileservice| inget just nu|
| Marcus Löf        |Endpoints för folder och files|map state| folderservice måste bli klar först|
| Mathilda Elfström |fileservice|forstätta med fileservice|--|
| Viktor Johansson  |folderservice, metod bygger upp mappträdet, get för folder| forstsätta med folderservice så klar|--|

#### Onsdag (2026-05-27)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |Folderlogik,personvy|fortsätta med personvy,api lapp||
| Astrid Skoglund   |spike tal/text, state,checklistor|forstätta med checklistor||
| Christian Gennari |fileservice|checklistorn||
| Linus Lönn        |fileservice,Api klickevent textnote komponent|fortsätter med Api klickevent textnote komponent||
| Marcus Löf        |state,Api klickevent textnote komponent|fortsätta med Api klickevent textnote komponent|krångel med github|
| Mathilda Elfström |fileservice,började på användarvänlighet|fortsätta med användarvänlighet||
| Viktor Johansson  |Folderlogik, aggrigerade personvy|skriva om i sql|          |

#### Torsdag (2026-05-28)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |mainview,quickaction| sjuk |          |
| Astrid Skoglund   | Checkliostor|fortästta med checklistor|startsida för demo |
| Christian Gennari |checklistor|fortsätta med checklistor|startsida för demo|
| Linus Lönn        |API textnote, code review, scss i checklista|fortsätta med scss för checklista|väntade in mainview för att slippa conflict|
| Marcus Löf        |Api textnote, code review, diskussioner kring flödet/ mapstrukt, fixade ikoner| hoppar runt lite där det behövs,kolla bilduppladdning| väntade in mainview för att slippa conflict|
| Mathilda Elfström |Textstorlek, förhandsvisning | Redigera filnamn, Desktop vy||
| Viktor Johansson  |api flöde, förhandsvisning, diskussioner om flödet| desktopvy||

#### Fredag (2026-05-29)

| Person            | Gjorde igår                                                           | Gör idag | Blockers |
|-------------------|-----------------------------------------------------------------------|----------|----------|
| André Pontén      | sjuk                                                                  |    ------|  --------|
| Astrid Skoglund   | checklistor överföring av data                                        | klarmarkering i checklist.||
| Christian Gennari | checklistor överföring av data,                                       |klarmarkering i checklist||
| Linus Lönn        | scss för checklist i två komponenter, mobil och desktop, code reviews |designe mösnter med stich. credding lapp||
| Marcus Löf        | api service för delete och redigera fil/folder namn, redigera button. |credding lapp|          |
| Mathilda Elfström | textstorlek, styling, visa fil                                        |Hoppar in där det behövs||
| Viktor Johansson  | visa fil, heaeder komponent, desktop läge                             |Hoppar in där det behövs.||

### Demo
Ta bort trestegsraketen i sidebar.
Checklista.
En "tom" mapp med ett plusknapp.

### Retro

**Vad gick bra?**
- Sprintplaneringen.
  - Skön struktur med den nya kolumnen för sprintens issues.
  - Bra att vi hade en MVP att jobba mot.
  - Bra planering av sprinten, tidslinje och att vi hade en tydlig bild av vad som skulle göras.
  - Bra mängd kort i sprinten.
- Det var bättre texter på issue och PR.
- Bra informationsflöde i gruppen.
- Bra samarbete i gruppen, vi är hjälpsamma mot varandra.
- Härlig stämning på kontoret.
- Bra gruppdynamik.
- Vi har en bra Astrid! + en bra Christian.
- Christian är nöjd att han fick jobba med en hel feature.
- Skrivit massa (bra) kod!

**Vad gick mindre bra?**
- Lite mer pepp och energi i gruppen som förra veckan.
- Att jag var tvungen att tänka på svåra saker ofta.
- Att vi inte stannade upp och funderade på vad som borde varit enskilda komponenter i vårt `main-view`-monster
- Bryta ut lappar till subissues - många PR blev större än lappens beskrivning.
- Refaktoreringsrundor inbakade i planeringen.
- Rita ännu mer!
- Linus vill kunna ännu mer Angular.

**Vad förbättrar vi till nästa sprint?**
- Rita mer vid diskussioner
- Fysisk tidslinje för var vi ska göra i ordning.
- Ge tid för reflektion och kodförbättring.

---

## Sprint 3

**Scrum master:** Linus Lönn

### Sprintplanering

#### Måndag (2026-06-01)

### Frågor till Johan

### Frågor till Oscar

### Standups

#### Tisdag (2026-06-02)

| Person            | Gjorde igår                                                                                            | Gör idag                      | Blockers |
|-------------------|--------------------------------------------------------------------------------------------------------|----------------------------------| NEJ |
| André Pontén      | Fuzzysort för searchbar, preview heic för iphone                                                       | [Bugg] Uppladdade filer          | NEJ |
| Astrid Skoglund   | Checklistor, codereview, löste att man kan ta bort allt innehåll i en mapp                             | Checklistor                      | NEJ |
| Christian Gennari | Checklistor & UX design                                                                                | Checklistor hela dagen.          | NEJ |
| Linus Lönn        | Sammanställningvyn                                                                                     | Sammanställningsvyn &Checklistor | NEJ |
| Marcus Löf        | Sammanställningsvyn                                                                                    | Sammanställningsvyn &Checklistor | NEJ |
| Mathilda Elfström | Fuzzysort för searchbar & heic för iphone stöd                                                         | Samla variabelnamn               | NEJ |
| Viktor Johansson  | Layout startsida, Fixade edit knappen , Får ej server error när db är tom, fixade zippning, bugglappar | Trådsäkring                      | NEJ |

#### Onsdag (2026-06-03)

| Person            | Gjorde igår                                                                      | Gör idag                                   | Blockers          |
|-------------------|----------------------------------------------------------------------------------|--------------------------------------------|-------------------|
| André Pontén      | Kan inte klicka på nyligen uppladdade filer, ladda upp filer vid dåligt internet | Ladda upp filer vid dåligt internet        | NEJ               |
| Astrid Skoglund   | Checklistor                                                                | Radera checklista, checklista sammanställningsvy | lucid biblioteket |
| Christian Gennari | Checklistor, kan ladda upp samma fil om och om igen                              | kan ladda upp samma fil om och om igen     | NEJ               |
| Linus Lönn        | Sammanställningsvyn, Codereviews, Påbörjarde pr                                  |              Checklistorsammanställningsvyn| NEJ               |
| Marcus Löf        | Sammanställningsvyn, Lägga till checklist om och om igen                         | Hoppar på något roligt så småningom        | NEJ               |
| Mathilda Elfström | Samla variabelnamn, Designen för darkmode                                 | Ladda upp filer om och om igen, Långsamt internet | NEJ               |
| Viktor Johansson  | Trådsäkring, Importera svg, fixade modaler                                       | Går att ladda upp samma fil om igen        | NEJ               |

#### Torsdag (2026-06-04)

| Person            | Gjorde igår                                                                  | Gör idag                                | Blockers |
|-------------------|------------------------------------------------------------------------------|-----------------------------------------|----------|
| André Pontén      |                                                                              |                                         |          |
| Astrid Skoglund   |Checklistor, summary checklistor                                              | Darkmode för summary                    | NEJ      |
| Christian Gennari |ladda upp filer om igen, flytta filer och mappar                              |bakåtknappen för checklsitor FIX         | NEJ      |
| Linus Lönn        |checklistor, summary checklistor                                              | summary checklistor, jag flytande idag  | NEJ      |
| Marcus Löf        |pr, codereview, merge conflicts, flytta mappar                                | flytande, inlämningsuppgift             | NEJ      |
| Mathilda Elfström |läste doc, flytta mappar                                                      | Jobbig testare                          | NEJ      |
| Viktor Johansson  |ladda upp filer om igen, ladda upp långsamt internet, flytta mappar           | css ninja, flytande i projektet         | NEJ      |

### Retro

**Vad gick bra?**
Prestigelöst
Lyhört
Strå till stacken - alla tog ansvar för sina uppgifter
Personer bidrog med idéer, frågor och perspektiv - vilket skapade förbättrat produktvärde.
Alla jobbade med alla
Vi blev bättre på att bryta ut lappar (bättre struktur på issues)
Uppnått varje mål vi satt
Lite dåligt med lappar inför sista dagen
Bra planering och prioritering
Bra gruppdynamik - haft extremt roligt tillsammans
Bra att vi använde oss av grottmålningar när orden inte räckte till
Lyckats leverera en fungerande produkt inom given deadline
Bra gäng
Parprogrammerat och problemlöst tillsammans för att nå bästa lösning
Stafettjobb - skönt att bli avlöst och få in ny energi
Tidslinjen
Bra Scrum-bags
Det har varit roligt 

**Vad gick mindre bra?**
Kommunikationen sista eftermiddagen som orsakade _incidenten_
Vi frångick scrum-lappar lite i slutet av sprinten
Stora lappar och PR
Självorganiseringskomponenten i Scrum - tekniskt
Mer tid i början för att undvika luckor i logik
"Fristående" komponenter - mer modulärt designat system