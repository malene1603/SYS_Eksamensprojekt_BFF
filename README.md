# BFF – Backend-for-Frontend kontra direkte klientkald

Synopsis-projekt i System Integration (E2026).

Projektet undersøger, hvordan en Backend-for-Frontend (BFF) påvirker svartid, dataoverførsel, fejlhåndtering og adgangskontrol sammenlignet med direkte kald fra klienten til de enkelte services.

Udgangspunktet er et event-system med to forskellige klienter: en mobilapp, der har brug for et enkelt og overskueligt arrangementsprogram, og et administrationsdashboard, der har brug for flere detaljer om arrangementer, lokaler og tilmeldinger.

## Hovedresultater

| Undersøgelse | Resultat |
|---|---|
| Svartid – sekventielle kald | BFF reducerer svartiden fra 218 ms til 110 ms for mobilen. |
| Svartid – parallelle kald | BFF og direkte parallelle kald har næsten samme svartid (109-110 ms). |
| Dataoverførsel til mobilen | BFF reducerer mængden af data med ca. 89 %. |
| Fejlhåndtering | Både BFF og klienten kan håndtere langsomme eller utilgængelige services og stadig returnere et delvist svar. |
| Caching | Svartiden reduceres fra 206 ms til 103 ms, men data kan være op til 60 sekunder gamle. |
| Adgangskontrol | BFF samler validering af tokens og brugerroller ét sted, mens services kan holdes utilgængelige direkte fra klienterne. |

De samlede resultater og deres betydning er beskrevet i [docs/results.md](docs/results.md).

## Projektets opbygning

Projektet består af følgende dele:

- **EventService:** Håndterer arrangementer og tilmeldinger.
- **VenueService:** Håndterer lokaler og deres kapacitet.
- **Bff:** Samler data fra de to services og tilpasser svarene til mobilappen og dashboardet. Håndterer også fejlhåndtering, caching og adgangskontrol.
- **ClientSim:** Simulerer mobilappen og dashboardet. Bruges til at sammenligne de forskellige løsninger og måle svartider og dataoverførsel.
- **Bff.Tests:** Indeholder integrationstests af BFF'ens funktionalitet.

## Forudsætninger

For at køre projektet skal følgende være installeret:

- Docker Desktop
- .NET 10 SDK

## Sådan startes projektet

Start med at oprette en lokal `.env`-fil ud fra eksempelfilen:

```bash
cp .env.example .env
```

Start derefter services og BFF:

```bash
docker compose up -d --build
```

I grundopsætningen er det kun BFF'en, der er tilgængelig udefra på port 5050. EventService og VenueService er kun tilgængelige internt i Docker-netværket.

## Kørsel af ClientSim

ClientSim bruges til at afprøve BFF'en og sammenligne den med direkte kald til services.

Eksempel på at køre adgangskontroltestene:

```bash
dotnet run --project ClientSim -- --suite auth
```

For at kunne sammenligne med direkte kald skal services også være tilgængelige fra værtsmaskinen. Det gøres med en ekstra Docker Compose-fil:

```bash
docker compose -f docker-compose.yml -f docker-compose.direct.yml up -d --build
```

Dette åbner også EventService på port 5001 og VenueService på port 5002.

## Tests

Projektets integrationstests køres med:

```bash
dotnet test
```

Testene undersøger blandt andet, om BFF'en samler data korrekt, håndterer langsomme services og returnerer de forventede HTTP-statuskoder ved forskellige brugerroller og adgangsforsøg.

## Dokumentation

Yderligere dokumentation findes i `docs/`:

| Fil | Indhold                                                          |
|---|------------------------------------------------------------------|
| [architecture.md](docs/architecture.md) | Projektets arkitektur, services, dataejerskab og adgangskontrol. |
| [decisions.md](docs/decisions.md) | Projektets hypoteser, valg og antagelser.                        |
| [results.md](docs/results.md) | Måle metoder, resultater og samlet vurdering.                    |

## Begrænsninger

Projektet er udviklet som et mindre forsøg og har derfor nogle afgrænsninger:

- Alle komponenter kører lokalt på samme maskine.
- Netværksforsinkelse er simuleret og afspejler ikke alle forhold i et rigtigt netværk.
- Services bruger in-memory data frem for en database.
- Der er ikke udført belastningstest med flere samtidige brugere.
- Adgangskontrol er samlet i BFF'en. Der anvendes ikke en ekstern identity provider.