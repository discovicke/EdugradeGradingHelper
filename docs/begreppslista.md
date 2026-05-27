# Begreppslista

> Det här dokumentet förklarar begrepp och förkortningar som används i projektet.
> Uppdateras löpande under projektets gång.

---

## Domänbegrepp

Begrepp kopplade till Johans verksamhet och bedömningsprocessen.

| Begrepp | Förklaring |
|---------|------------|
|         |            |

---

## Tekniska begrepp

Begrepp kopplade till teknik, arkitektur och verktyg som används i projektet.

| Begrepp           | Förklaring                                                                                                                                                                                                                                                                                                                                             |
|-------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Entitet**       | En entitet är i detta sammanhang en `kurs`, en `grupp` eller en `person`                                                                                                                                                                                                                                                                               |
| **Traversal**     | Att gå igenom en struktur, nod för nod. Det är bara ett fint ord för "besöka alla delar" av exempelvis ett träd eller en graf.<br/>    - Att traversera nedåt = börja på Root, gå igenom varje mapp och undermapp tills du nått alla noder.<br/>- Att traversera uppåt (parent-kedja) = börja på en nod och följ föräldrarna hela vägen upp till roten |
| **BFS**           | `Breadth-First Search`:<br/>Man söker innehåll nivå för nivå i stället för att gå djupt i en gren först. Detta är effektivt för att samla filer från hela undernivån utan att riskera stack overflow.`BFS` använder en kö för att hålla koll på vilka mappar som ska besökas härnäst, vilket gör det mer robust för djupa träd.                        |
| **DFS**           | `Depth-First Search`:<br/>Motsatsen till `BFS` är `DFS`. `DFS` går djupt i en gren först, vilket kan leda till stack overflow om trädet är väldigt djupt.                                                                                                                                                                                              |
| **Deduplicering** | Om samma fil finns i både en parent-mapp och en undermapp, så inkluderas den bara en gång i resultatet. Risken för att detta kan ske är liten, men vore tråkigt om vår backend har samma fil med samma `ID` i två mappar.                                                                                                                              |
| **Aggregering** | Att samla alla filer från en parent-kedja och alla undermappar i en enda lista som returneras till frontend. |

---

## Scrum och arbetsprocess

Begrepp kopplade till hur vi arbetar i projektet.

| Begrepp                                  | Förklaring                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
|------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Featurebased mappstruktur i Frontend** | Vi försöker samla alla filer som rör en feature i en mapp. Exempel i frontend: Vi har en feature för "Fileview" - samlar alla filer (komponentfil, styling, service mm) i samma mapp. Om det är återanvändningsbar kod (ex service eller fil som hanterar state som fler komponenter kan använda) ska det läggas i en gemensam "Service"-mapp för att lättare hitta det som söks. Vi strävar efter att särskilja features så att det blir lättare att arbeta agilt. |
| **Namngivning Angular**                  | Vi namnger "old school": <namn på fil>.<typ av fil> Exempel: fileview.component --> blir fileview.component.ts när vi skapar komponenten i terminalen, eller fileview.service --> blir fileview.service.ts när vi skapar service i terminalen                                                                                                                                                                                                                       |
| **Mappstruktur Backend**                 | Horisontell struktur (Mappar: Endpoints, Services, Models, Data, Helpers, osv ). Christian är Backend-strukturansvarig som vi kan kolla av sortering av filer med.                                                                                                                                                                                                                                                                                                  |
| **Co-author**                            | Vid parprogrammering lägger vi till de som bidragit till koden som co-author genom att skriva                                                                                                                                                                                                                                                                                                                                                                       

```
$ git commit -m "nånting
>
> Co-authored-by: NAME <NAME@EXAMPLE.COM>
> Co-authored-by: ANOTHER-NAME <ANOTHER-NAME@EXAMPLE.COM>"
```

Använd den epostadress som är kopplad till ert github-konto. Det går också att lägga till co-author direkt när man
skriver en commit i gitHub Desktop (om man hellre vill använda det).
|
