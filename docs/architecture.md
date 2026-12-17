# Arkitektur

## Overblik

Projektet består af to services, en Backend-for-Frontend (BFF) og en klient, der bruges til at simulere mobilappen og administrationsdashboardet.

De to services har hver deres ansvarsområde:

- **EventService** håndterer arrangementer og tilmeldinger.
- **VenueService** håndterer lokaler og deres kapacitet.

BFF'en fungerer som et mellemled mellem klienterne og de to services. Den henter data fra de relevante services, samler oplysningerne og sender et tilpasset svar tilbage til klienten.

Der er to måder at hente data på i projektet:

1. **Direkte kald:** Klienten kommunikerer direkte med EventService og VenueService.
2. **Via BFF:** Klienten sender ét kald til BFF'en, som selv henter data fra de to services.

Normalt er det kun BFF'en, der er tilgængelig udefra. For at kunne teste direkte kald fra klienterne har jeg lavet en ekstra Docker Compose-fil, som også gør EventService og VenueService tilgængelige.

## Dataejerskab

Hver service har ansvar for sine egne data.

| Service | Ansvar | Relation til andre data |
|---|---|---|
| EventService | Arrangementer og tilmeldinger | Et arrangement indeholder en reference til et lokale (`venueId`). |
| VenueService | Lokaler og kapacitet | Kender ikke til arrangementerne. |
| BFF | Samler og tilpasser data | Ejer ikke selv data, men henter dem fra de to services. |

Opdelingen betyder, at EventService ikke behøver at kende alle oplysninger om et lokale. Den gemmer blot en reference til det. Når klienten har brug for oplysninger om arrangementet og lokalet samlet, sørger BFF'en for at hente og kombinere dem.

## Endpoints

### EventService

| Endpoint | Funktion |
|---|---|
| `GET /api/events` | Henter alle arrangementer med blandt andet titel, tidspunkt og beskrivelse. |
| `GET /api/events/registrations` | Henter antallet af tilmeldte til hvert arrangement. |
| `GET /api/events/{id}/attendees` | Henter navnene på deltagerne til et bestemt arrangement. |

### VenueService

| Endpoint | Funktion |
|---|---|
| `GET /api/venues` | Henter oplysninger om lokaler, herunder navn, adresse og kapacitet. |
| `PUT /api/venues/{id}/capacity` | Opdaterer kapaciteten for et lokale. Bruges blandt andet til at demonstrere caching. |

### BFF

| Endpoint | Funktion | Adgang |
|---|---|---|
| `GET /api/mobile/programme` | Henter et kompakt arrangementsprogram med titler, tidspunkter og lokalenavne. | Gyldigt token |
| `GET /api/dashboard/events` | Henter arrangementer med oplysninger om lokaler, kapacitet, tilmeldinger og fyldningsgrad. | Rollen `organiser` |
| `GET /api/dashboard/events/{id}/attendees` | Henter deltagerlisten for et arrangement. | Rollen `organiser` |

## Opbygning og lagdeling

Projektet er opdelt i flere lag, så de forskellige dele har hvert deres ansvar.

### EventService og VenueService

De to services har en forholdsvis enkel opbygning:

- **Controllers:** Modtager HTTP-kald og sender svar tilbage.
- **Domain:** Indeholder de centrale modeller og interfaces til håndtering af data.
- **Infrastructure:** Indeholder den konkrete håndtering af data. I projektet bruges in-memory repositories, som betyder, at data opbevares i hukommelsen frem for i en database.
- **Contracts:** Indeholder de DTO'er, som bruges til at sende data gennem API'erne.

### BFF

BFF'en har lidt flere opgaver og er derfor opdelt i flere dele:

- **Controllers:** Modtager kald fra klienterne og returnerer svar.
- **Application:** Indeholder logikken til at hente, samle og tilpasse data til mobilappen og dashboardet.
- **Clients:** Står for kommunikationen med EventService og VenueService.
- **Contracts:** Indeholder DTO'er til både de data, BFF'en modtager fra services, og de svar, den sender videre til klienterne.
- **Infrastructure:** Indeholder blandt andet opsætningen af JWT-baseret adgangskontrol.

På den måde er det BFF'en, der tager sig af at kombinere data og tilpasse dem til de forskellige klienters behov.

## Fejlhåndtering

BFF'en skal kunne håndtere situationer, hvor en af de services, den henter data fra, er langsom eller ikke svarer.

Der er derfor forskel på, hvilke data der betragtes som nødvendige, og hvilke der blot giver ekstra information.

| Data | Betydning | Timeout | Håndtering ved fejl |
|---|---|---:|---|
| Arrangementer | Nødvendige grunddata | 1000 ms | BFF'en returnerer HTTP 503, hvis data ikke kan hentes. |
| Lokaler | Ekstra oplysninger | 500 ms | BFF'en returnerer et delvist svar uden lokalenavne. |
| Tilmeldinger | Ekstra oplysninger | 500 ms | BFF'en returnerer et delvist svar uden oplysninger om tilmeldinger. |

Hvis oplysninger om lokaler eller tilmeldinger mangler, kan klienten stadig modtage de resterende data. Svaret markeres med `partial: true`, så klienten kan se, at det ikke indeholder alle oplysninger.

Hvis arrangementerne ikke kan hentes, kan BFF'en ikke danne et brugbart svar og returnerer derfor HTTP 503 (Service Unavailable).

Timeout og håndtering af fejl er samlet i BFF'en, så de samme regler ikke skal implementeres flere steder.

## Caching

BFF'en bruger caching til at undgå unødvendige kald til de bagvedliggende services.

Når BFF'en har hentet data, kan den gemme dem midlertidigt og genbruge dem ved efterfølgende forespørgsler.

Projektet bruger følgende cachetider:

| Data | Cachetid |
|---|---:|
| Arrangementer | 30 sekunder |
| Lokaler | 60 sekunder |
| Tilmeldinger | Ingen caching |

Cachetiderne på 30 og 60 sekunder er valgt af hensyn til forsøget, så det er muligt at demonstrere caching og undersøge betydningen af forældede data inden for en overskuelig tidsramme.

I en produktionsløsning kunne det give mening at vælge væsentligt længere cachetider. Arrangementer og lokaler ændres typisk ikke særlig ofte, og derfor vil dataene ofte kunne genbruges i længere tid uden at give problemer.

Tilmeldinger caches ikke, fordi antallet af tilmeldte kan ændre sig løbende, og det derfor er mere relevant at hente de nyeste oplysninger.

BFF'en sender en `X-Cache`-header med svaret:

- `HIT`: Data blev hentet fra cachen.
- `MISS`: Data blev hentet fra den bagvedliggende service.

Caching kan slås fra med miljøvariablen `CACHE_ENABLED=false`.

En ulempe ved caching er, at klienten kan modtage forældede oplysninger. Det er derfor en afvejning mellem hurtigere svartider og opdaterede data.

## Adgangskontrol

BFF'en bruger JWT-tokens til at kontrollere, hvem der har adgang til de forskellige endpoints.

Et token indeholder blandt andet oplysninger om brugerens rolle. BFF'en kontrollerer både, at tokenet er gyldigt, og at brugeren har den nødvendige rolle.

Projektet bruger to roller:

| Rolle | Adgang |
|---|---|
| `attendee` | Kan hente arrangementsprogrammet til mobilappen. |
| `organiser` | Kan hente dashboarddata og deltagerlister. |

Hvis en bruger ikke sender et gyldigt token, returneres HTTP 401 (Unauthorized).

Hvis brugeren har et gyldigt token, men ikke den nødvendige rolle, returneres HTTP 403 (Forbidden).

I projektet er det kun BFF'en, der validerer tokens. EventService og VenueService har ikke deres egen adgangskontrol og er derfor ikke åbne for direkte adgang i den normale Docker-opsætning.

Det betyder, at BFF'en fungerer som adgangsgrænse til services. Det er også en af grundene til, at det er vigtigt at beskytte BFF'en mod uautoriseret adgang.

## Samspillet mellem komponenterne

Når mobilappen skal hente arrangementsprogrammet via BFF'en, foregår det overordnet sådan:

1. Mobilappen sender en forespørgsel til BFF'en med et gyldigt token.
2. BFF'en kontrollerer tokenet.
3. BFF'en henter arrangementer fra EventService og oplysninger om lokaler fra VenueService.
4. BFF'en samler oplysningerne og tilpasser dem til mobilappens behov.
5. Mobilappen modtager ét samlet svar.

Ved direkte kald springer klienten BFF'en over og kontakter selv de to services. Det betyder, at klienten også selv skal stå for at samle og tilpasse oplysningerne.

Det er forskellen mellem de to løsninger, som projektets målinger og undersøgelser tager udgangspunkt i.