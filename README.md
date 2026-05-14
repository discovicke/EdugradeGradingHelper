# Bedömningsverktyg för Johan Delin / Edugrade

> Skolprojekt HT2025/VT2026 – Systemutvecklare .NET med AI-kompetens, Edugrade Hudiksvall

## Vad är det här?

Ett webbaserat verktyg som förenklar Johan Delins administrativa arbete vid genomförande och bedömning av
beredskapsutbildningar (OCN/Credding-flödet).

Idag hanterar Johan manuellt hundratals bilder och anteckningar i mappar på datorn efter varje utbildningstillfälle. Det
här verktyget ersätter den mappstrukturen med ett mobilanpassat webbgränssnitt.

## Roller

| Roll                   | Person                                                                                                        |
|------------------------|---------------------------------------------------------------------------------------------------------------|
| Kund                   | Johan Delin                                                                                                   |
| Produktägare           | Oscar Marcusson                                                                                               |
| Scrum Master (vecka 1) | Viktor Johansson                                                                                              |
| Scrum Master (vecka 2) | Marcus Löf                                                                                                    |
| Scrum Master (vecka 3) | Linus Lönn                                                                                                    |
| Utvecklare             | André Pontén, Astrid Skoglund, Christian Gennari, Viktor Johansson, Linus Lönn, Marcus Löf, Mathilda Elfström |

## Tech stack

| Lager    | Teknik                               |
|----------|--------------------------------------|
| Backend  | ASP.NET Core, Minimal API            |
| Frontend | Angular                              |
| Databas  | TBD (EF Core, Postgres eller SQLite) |
| Deploy   | Ska vi ha? Lokalt eller cloud?       |

## Dokumentation

* [`docs/projektbeskrivning.md`](docs/projektbeskrivning.md) – Bakgrund, mål och scope
* [`docs/processbeskrivning.md`](docs/processbeskrivning.md) – Johans nuvarande arbetsprocess (steg 1–16)
* [`docs/spec.md`](docs/spec.md) – Grundspecifikation och MVP-förslag
* [`docs/sprint-planering.md`](docs/sprint-planering.md) – Sprintstruktur och ceremonier

## Sprintstruktur

Förslag på sprintstruktur:

| Sprint | Vecka    | Fokus |
| --- |----------| --- |
| Sprint 1 | Vecka 21 | Setup, datamodell, grundläggande CRUD |
| Sprint 2 | Vecka 22 | Media, anteckningar, personvy |
| Sprint 3 | Vecka 23 | Polish, buggar, ev. bonus-features |

**Ceremonier varje vecka:**

* **Måndag** - Sprintplanering
* **Dagligen** - Standup (kort, vad gjordes/planeras/blockers?)
* (gissningsvis) **Fredag** - Demo (kund + produktägare) + Retro

## Köra lokalt

> Instruktioner läggs till när projektet är satt upp.

## Issues & milestones

Se [Issues](../../issues) och [Milestones](../../milestones).  
Labels som används: `backend`, `frontend`, `infra`, `design`, `bug`, `spike`, `bonus`.