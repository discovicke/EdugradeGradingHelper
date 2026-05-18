# Begreppslista

> Det här dokumentet förklarar begrepp och förkortningar som används i projektet.
> Uppdateras löpande under projektets gång.

---

## Domänbegrepp

Begrepp kopplade till Johans verksamhet och bedömningsprocessen.

| Begrepp | Förklaring |
|---|---|
| | |

---

## Tekniska begrepp

Begrepp kopplade till teknik, arkitektur och verktyg som används i projektet.

| Begrepp | Förklaring |
|---|---|
| **Entitet** | En entitet är i detta sammanhang en `kurs`, en `grupp` eller en `person` |

---

## Scrum och arbetsprocess

Begrepp kopplade till hur vi arbetar i projektet.

| Begrepp | Förklaring |
|---|---|
| **Featurebased mappstruktur i Frontend** | Vi försöker samla alla filer som rör en feature i en mapp. Exempel i frontend: Vi har en feature för "Fileview" - samlar alla filer (komponentfil, styling, service mm) i samma mapp. Om det är återanvändningsbar kod (ex service eller fil som hanterar state som fler komponenter kan använda) ska det läggas i en gemensam "Service"-mapp för att lättare hitta det som söks. Vi strävar efter att särskilja features så att det blir lättare att arbeta agilt.|
| **Namngivning Angular** | Vi namnger "old school": <namn på fil>.<typ av fil> Exempel: fileview.component --> blir fileview.component.ts när vi skapar komponenten i terminalen, eller fileview.service --> blir fileview.service.ts när vi skapar service i terminalen  |
| **Mappstruktur Backend** | Horisontell struktur (Mappar: Endpoints, Services, Models, Data, Helpers, osv ). Christian är Backend-strukturansvarig som vi kan kolla av sortering av filer med. |
| **Co-author** | Vid parprogrammering lägger vi till de som bidragit till koden som co-author genom att skriva
```
$ git commit -m "nånting"
>
> Co-authored-by: NAME <NAME@EXAMPLE.COM>
> Co-authored-by: ANOTHER-NAME <ANOTHER-NAME@EXAMPLE.COM>
````
Använd den epostadress som är kopplad till ert github-konto. Det går också att lägga till co-author direkt när man skriver en commit i gitHub Desktop (om man hellre vill använda det).
|
