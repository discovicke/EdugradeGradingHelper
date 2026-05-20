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

#### Måndag (2026-05-18)

| Person            | Gjorde igår                          | Gör idag                                       | Blockers     |
|-------------------|--------------------------------------|------------------------------------------------|--------------|
| André Pontén      | Initierade Angular-projektet         | Frontend - Textanteckningar                    | Mockuplappen |
| Astrid Skoglund   | Skrev dokumentation från möten       | Frontend - Kortlistvy                          | Mockuplappen |
| Christian Gennari | Initierade ASP.NET & Angular         | Backend - Konfigurera Scalar                   | -            |
| Linus Lönn        | Mockup-design                        | Göra klart mockupdesign, sedan Kortlistvyn     | -            |
| Marcus Löf        | Startade inte upp arbete pga sjukdom | Frontend - Textanteckningar                    | Mockuplappen |
| Mathilda Elfström | Mockup-design                        | Göra klart mockupdesign, sedan Kortkomponenten | -            |
| Viktor Johansson  | Mockup-design                        | Göra klart mockupdesign, sedan Kortkomponenten | -            |

#### Tisdag (2026-05-19)

| Person            | Gjorde igår                                                        | Gör idag                | Blockers     |
|-------------------|--------------------------------------------------------------------|-------------------------|--------------|
| André Pontén      | Inputfältet för anteckningar                                       | Kolla på databaslösning | -            |
| Astrid Skoglund   | Konfiguration i backend, kortlistvyn i frontend                    | Kameraintegration       | -            |
| Christian Gennari | Konfiguration i backend, databaslösning, skapade QuickAction-menyn | Databaslösning          | -            |
| Linus Lönn        | Mockdesign, kortlistvyn i frontend                                 | Kameraintegration       | -            |
| Marcus Löf        | Inputfält för anteckningar                                         | Hur man lagrar filer    | -            |
| Mathilda Elfström | Mockdesign, kortkomponten                                          | Kortkomponent           | -            |
| Viktor Johansson  | Mockdesign, QuickAction-meny                                       | Kortkomponent           | Skapa mappar |

#### Onsdag (2026-05-20)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Torsdag (2026-05-21)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Fredag (2026-05-22)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

### Retro

**Vad gick bra?**

**Vad gick mindre bra?**

**Vad förbättrar vi till nästa sprint?**

---

## Sprint 2

**Scrum master:** Marcus Löf

### Frågor till Johan

### Frågor till Oscar

### Standups

#### Måndag (2026-05-25)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Tisdag (2026-05-26)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Onsdag (2026-05-27)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Torsdag (2026-05-28)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Fredag (2026-05-29)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

### Retro

**Vad gick bra?**

**Vad gick mindre bra?**

**Vad förbättrar vi till nästa sprint?**

---

## Sprint 3

**Scrum master:** Linus Lönn

### Frågor till Johan

### Frågor till Oscar

### Standups

#### Måndag (2026-06-01)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Tisdag (2026-06-02)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Onsdag (2026-06-03)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Torsdag (2026-06-04)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

#### Fredag (2026-06-05)

| Person            | Gjorde igår | Gör idag | Blockers |
|-------------------|-------------|----------|----------|
| André Pontén      |             |          |          |
| Astrid Skoglund   |             |          |          |
| Christian Gennari |             |          |          |
| Linus Lönn        |             |          |          |
| Marcus Löf        |             |          |          |
| Mathilda Elfström |             |          |          |
| Viktor Johansson  |             |          |          |

### Retro

**Vad gick bra?**

**Vad gick mindre bra?**

**Vad förbättrar vi till nästa sprint?**