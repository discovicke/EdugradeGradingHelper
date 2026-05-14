# Specifikation – MVP

> Skriven av produktägare Oscar efter möten med Johan Delin.

---

## Tech stack (förvald)

| Lager    | Val                                                                 | Länk                                                                            |
|----------|---------------------------------------------------------------------|---------------------------------------------------------------------------------|
| Backend  | ASP.NET Core, Minimal API                                           | [docs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis) |
| Frontend | Angular                                                             | [angular.dev](https://angular.dev/)                                             |
| Mobil    | Mobilanpassad webb i första hand (Android-app som önskemål, ej MVP) |                                                                                 |
| Deploy   | Lokalt ELLER cloud - bygg inte in oss i ett hörn                    |                                                                                 |

---

## Problemet som ska lösas

Johan sitter idag och hanterar mycket anteckningar och bilder för varje person i
utbildningen, så att han vet vad han ska fylla i när utbildningen är klar och
det ska skickas in till relevanta myndigheter.

Mappar skapas för varje utbildningsmoment liksom varje grupp i detta moment, och kan exempelvis se ut
såhär när han är klar:

```
kursnamn-2026
├── Fnatte-Knatte
|   ├──fnatte-anteckningar.txt
|   ├──knatte-anteckningar.txt
|   ├──bild1.jpg
|   ├──bild2.jpg
|   ├──bild3.jpg
|   ├──bild4-fnatte.jpg
|   └──bild5-knatte.jpg
|
├── Kajsa-Långben
|   ├──kajsa-anteckningar.txt
|   ├──långben-anteckningar.txt
|   ├──bild1.jpg
|   ├──bild2-kajsa.jpg
|   └──bild3-kajsa.jpg
|
└── Kalle-Tjatte
    ├──kalle-anteckningar.txt
    ├──tjatte-anteckningar.txt
    └──bild1.jpg
```

Målet är att ersätta detta med ett webbgränssnitt.

---

## MVP – Kravlista

### Kurstillfällen

- [ ] Skapa nytt kurstillfälle med valfritt namn
- [ ] Lista befintliga kurstillfällen

### Grupper och deltagare

- [ ] Skapa grupper under ett kurstillfälle
- [ ] Koppla deltagare till ett kurstillfälle
- [ ] Placera deltagare i grupper

### Anteckningar

- [ ] Lägg till textanteckning på: kurstillfälle / grupp / enskild person
- [ ] Spela in ljud (mikrofon) och koppla till: kurstillfälle / grupp / person
- [ ] **Bonus:** Automatisk röst-till-text för ljudanteckningar

### Media och filer

- [ ] Ta bild med kameran och koppla till: kurstillfälle / grupp / person
- [ ] Ladda upp fil och koppla till: kurstillfälle / grupp / person

### Personvy

- [ ] Samlad vy per deltagare för ett kurstillfälle
    - Visar allt för hela tillfället
    - Visar allt för alla grupper personen ingår i
    - Visar allt som är kopplat direkt till personen
    - (Bilder, texter, ljud, filer)

---

## Datamodell (föreslagen)

```
Kurstillfälle
  ├── namn
  ├── datum
  └── ...

Grupp
  ├── namn
  └── kurstillfälle_id

Deltagare
  ├── namn
  ├── kurstillfälle_id
  └── grupp_id (0..n grupper)

Anteckning / Media
  ├── typ (text | ljud | bild | fil)
  ├── innehåll / filsökväg
  ├── scope: kurstillfälle_id | grupp_id | deltagare_id
  └── skapad_av, skapad_datum
```

---

## Icke-funktionella krav

- Mobilanpassad (primäranvändning är i fält med telefon)
- Fungerar i dåliga nätverksförhållanden (offline-stöd = bonus)
- Applikationen riktar sig till ansvarig person (Johan), inte till kursdeltagarna
