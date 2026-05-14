# Projektbeskrivning

## Bakgrund

Johan Delin ansvarar för beredskapsutbildningar vid Stadsnätsföreningens OCN-certifierade program. Sedan starten har Johan utbildat ca 300 personer och förvaltar ca 1 000 bilder som underlag för bedömning.

Bedömningsprocessen kräver idag att Johan:

- Skapar och namnger mappar manuellt för varje utbildningstillfälle och grupp
- Sorterar bilder och anteckningar manuellt per person
- Kopierar/klistrar text i Credding (OCN-plattformen) vid inrapportering

Det är ett tidsödande och felkänsligt arbete som är ett perfekt mål för automatisering.

## Mål

Förenkla eller eliminera det manuella administrativa arbetet för Johan, framförallt:

1. Ersätta den manuella mappstrukturen med ett strukturerat digitalt gränssnitt
2. Göra det enkelt att koppla anteckningar och bilder till rätt person/grupp/tillfälle direkt i fält (ofta på mobil, i dåligt väder)
3. Ge en samlad vy per deltagare inför inrapporteringen i Credding

## Scope och begränsningar

- **I scope (MVP):** Mobilanpassad webbapp för Johan. Kurstillfällen, grupper, deltagare, text-/ljud-/bildanteckningar, personvy.
- **Utanför scope:** Integration med Credding/OCN direkt, utbildningsintyg, deltagarvyer.
- **Osäkert:** Deployment-miljö (lokalt vs cloud) - håll dörren öppen åt båda håll.
- **Bonusmål:** Röst-till-text för anteckningar.

## Utbildningar som berörs

Primärt FIB (Fibertekniker i beredskapsfunktion). Processen är snarlik för övriga utbildningar - skillnaden är vilka moment som bedöms. En lösning för FIB bör enkelt kunna anpassas.

## Definition of Done (övergripande)

En feature är klar när:

- Den är mergad till `main` via PR
- Grundläggande felhantering finns på plats
- Den kan demonstreras fungerande för produktägare
