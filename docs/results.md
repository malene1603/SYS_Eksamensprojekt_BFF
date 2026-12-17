# Resultater

Her samles resultaterne fra ClientSim-målingerne. Formålet er at sammenligne direkte klientkald med BFF-løsningen med fokus på svartid, datamængde, fejlhåndtering, caching og adgangskontrol.

Målingerne er gemt i `results/*.csv` og kan genskabes med scriptet `scripts/summarize.py`.

## Testopsætning

- Der udføres 100 kørsler pr. måling og 30 kørsler ved fejlscenarier.
- De første 5 kørsler bruges som opvarmning og indgår ikke i resultaterne.
- Resultaterne vises som median og p95.
- Netværksforsinkelsen er enten 0 eller 100 ms pr. kald fra klienten til backend'en.
- Alle komponenter kører lokalt på samme computer via Docker Desktop med .NET 10.

Medianen viser den typiske svartid. p95 viser den svartid, som 95 % af kørslerne ligger under. Det giver et billede af både den almindelige svartid og de langsommere forespørgsler.

## 1. Svartid og datamængde

### Svartid

Tabellen viser median og p95 for de tre tilgange: sekventielle direkte kald, parallelle direkte kald og BFF.

| Netværksforsinkelse | Klient    | Direkte sekventielt | Direkte parallelt |              BFF |
| ------------------- | --------- | ------------------: | ----------------: | ---------------: |
| 0 ms                | Mobil     |      13 ms (p95 15) |      7 ms (p95 8) |     7 ms (p95 8) |
| 0 ms                | Dashboard |      20 ms (p95 23) |      7 ms (p95 8) |     7 ms (p95 8) |
| 100 ms              | Mobil     |    218 ms (p95 219) |  109 ms (p95 110) | 110 ms (p95 112) |
| 100 ms              | Dashboard |    326 ms (p95 330) |  109 ms (p95 110) | 110 ms (p95 112) |

Tallene viser, at sekventielle direkte kald bliver væsentligt langsommere, når netværksforsinkelsen øges, fordi klienten skal vente på hvert kald, før det næste kan foretages.

BFF'en samler kald til de bagvedliggende services i ét klientkald. Derfor er den cirka 50 % hurtigere end sekventielle direkte kald for mobilvisningen og cirka 66 % hurtigere for dashboardet.

BFF'en er derimod ikke hurtigere end parallelle direkte kald.

### Datamængde

En anden forskel er, hvor meget data klienten skal hente.

| Klient    | Direkte kald |         BFF | Reduktion |
| --------- | -----------: | ----------: | --------: |
| Mobil     | 20.361 bytes | 2.320 bytes |      89 % |
| Dashboard | 21.088 bytes | 5.545 bytes |      74 % |

BFF'en sender kun de data, som den enkelte klient har brug for. Mobilvisningen får eksempelvis titel, tidspunkt og lokalenavn i stedet for hele arrangementets oplysninger.

Det betyder, at BFF'en reducerer datamængden markant, selvom svartiden er næsten den samme som ved parallelle direkte kald.

Begrænsning: ClientSim bruger en fast netværksforsinkelse på 0 eller 100 ms, uanset hvor meget data der sendes. Derfor afspejler svartidsmålingerne ikke den ekstra fordel, der kan være ved at sende mindre data over et langsomt netværk.

## 2. Fejlhåndtering

Her undersøges det, hvordan løsningerne reagerer, når VenueService bliver langsom eller utilgængelig, eller når selve BFF'en er nede.

Målingerne er foretaget med 100 ms netværksforsinkelse og 30 kørsler pr. scenarie.

| Scenarie             | Klient    |          Direkte parallelt |                        BFF |
| -------------------- | --------- | -------------------------: | -------------------------: |
| Normal drift         | Mobil     |                     109 ms |                     109 ms |
| Normal drift         | Dashboard |                     109 ms |                     111 ms |
| VenueService langsom | Mobil     | 603 ms, delvist svar 30/30 | 607 ms, delvist svar 30/30 |
| VenueService langsom | Dashboard | 603 ms, delvist svar 30/30 | 607 ms, delvist svar 30/30 |
| VenueService stoppet | Mobil     | 109 ms, delvist svar 30/30 | 109 ms, delvist svar 30/30 |
| VenueService stoppet | Dashboard | 109 ms, delvist svar 30/30 | 110 ms, delvist svar 30/30 |
| BFF stoppet          | Mobil     |         109 ms, svar 30/30 |  Intet brugbart svar 30/30 |
| BFF stoppet          | Dashboard |         109 ms, svar 30/30 |  Intet brugbart svar 30/30 |

Når VenueService bliver langsom, returnerer begge løsninger et delvist svar efter cirka 600 ms i stedet for at vente på, at servicen bruger hele sin behandlingstid på 2 sekunder. Mobilprogrammet kan stadig vises, men uden lokalenavne.

Når VenueService er stoppet, kommer svaret hurtigere, fordi forbindelsen afvises med det samme.

Målingerne viser, at fejlhåndtering kan implementeres både i klienten og i BFF'en. Forskellen er, hvor logikken placeres. I BFF-løsningen er timeout og fallback samlet i `DownstreamCall.cs`, mens den direkte løsning kræver lignende logik i hver klient.

Målingen med en stoppet BFF viser også en ulempe ved løsningen. Når BFF'en er nede, kan klienten ikke hente data gennem den. Ved direkte kald virker kommunikationen med services stadig.

Det gør BFF'en til et ekstra fejlpunkt.

## 3. Caching

Caching undersøges ved at sammenligne svartiden med og uden cache. I forsøget er behandlingstiden i de bagvedliggende services sat til 100 ms for at gøre forskellen tydeligere.

| Scenarie        | Median |    p95 |
| --------------- | -----: | -----: |
| Cache slået fra | 206 ms | 212 ms |
| Cache slået til | 103 ms | 104 ms |

Med caching bliver svartiden reduceret med cirka 50 %, fordi BFF'en kan genbruge data uden at skulle hente dem fra services igen.

Der blev også testet, hvad der sker, når data ændres, mens de stadig ligger i cachen:

| Kald                                          | X-Cache | Kapacitet |
| --------------------------------------------- | ------- | --------: |
| Første kald                                   | MISS    |        30 |
| Andet kald efter kapaciteten er ændret til 99 | HIT     |        30 |
| Tredje kald efter 61 sekunder                 | MISS    |        99 |

Ved andet kald returneres den gamle kapacitet på 30, selvom den er blevet ændret til 99. Det skyldes, at BFF'en stadig bruger data fra cachen. Først efter de 60 sekunder er gået, hentes den nye kapacitet fra VenueService.

Det viser, at caching kan gøre svartiden hurtigere, men også betyde, at klienten ikke altid får de nyeste data.

## 4. Adgangskontrol

Her testes det om adgangskontrollen fungerer med de forskellige brugerroller, og hvad der sker, når services er åbne for direkte kald.

| Request                                        | Kun BFF åben       | Services åbne |
| ---------------------------------------------- | ------------------ | ------------- |
| Mobil uden token                               | 401                | 401           |
| Mobil med attendee-token                       | 200                | 200           |
| Dashboard med attendee-token                   | 403                | 403           |
| Dashboard med organiser-token                  | 200                | 200           |
| Deltagerliste med attendee-token               | 403                | 403           |
| Deltagerliste med organiser-token              | 200                | 200           |
| Direkte EventService, deltagerliste uden token | Forbindelse afvist | 200           |

Når klienterne bruger BFF'en, er det BFF'en, der kontrollerer tokens og brugerroller. Det betyder, at en deltager godt kan hente programmet fra mobilendpointet, men ikke få adgang til dashboardet eller deltagerlisterne, som kun er beregnet til arrangører.

Jeg har også testet at kalde EventService direkte. Her kunne deltagerlisten hentes uden token, når servicen var åbnet for direkte adgang. Det viser, at adgangskontrollen i BFF'en kun beskytter services, hvis klienterne ikke kan tilgå dem direkte.

I projektet er det derfor BFF'en, der står for adgangskontrollen. I en større løsning ville det også være relevant at sikre, at services kun kan kommunikere med de services, de har tillid til.

## 5. Kodekompleksitet

BFF'en gør klienterne enklere, fordi de kun skal foretage ét kald og ikke selv skal samle data fra flere services. Til gengæld flyttes en del af logikken over i BFF'en, som skal udvikles og vedligeholdes.

Det betyder, at BFF'en giver en ekstra komponent i systemet og dermed også mere kode og flere ting, der skal holdes styr på. Hvis flere klienter har forskellige behov for data fra de samme services, kan det dog være en fordel at samle logikken ét sted frem for at implementere den flere gange.

## 6. Samlet vurdering af hypoteserne

| Hypotese                                                                      | Resultat     | Begrundelse                                                                                           |
| ----------------------------------------------------------------------------- | ------------ | ----------------------------------------------------------------------------------------------------- |
| H1: BFF er hurtigere end sekventielle direkte kald                            | Understøttet | BFF'en er cirka 50-66 % hurtigere.                                                                    |
| H2: BFF er ikke hurtigere end parallelle direkte kald, men sender mindre data | Understøttet | Svartiderne er næsten ens, men BFF'en reducerer datamængden med 89 % for mobil og 74 % for dashboard. |
| H3: Fejlhåndtering kan samles i BFF'en                                        | Understøttet | Begge løsninger håndterer fejl, men BFF'en samler logikken ét sted.                                   |
| H4: BFF samler adgangskontrol, men bliver et ekstra fejlpunkt                 | Understøttet | Adgangskontrollen virker, men klienterne er afhængige af BFF'en.                                      |
| H5: Caching reducerer svartiden, men kan give forældede data                  | Understøttet | Svartiden falder fra 206 til 103 ms, men cachen kan indeholde gamle oplysninger.                      |

## 7. Samlet konklusion

Forsøgene viser, at en BFF kan have flere fordele sammenlignet med direkte klientkald, men at det afhænger af situationen.

BFF'en giver markant kortere svartider end sekventielle direkte kald og sender væsentligt mindre data til klienterne. Den er dog ikke hurtigere end parallelle direkte kald, hvor klienten selv henter data samtidig.

Fordelen ligger derfor ikke kun i svartiden, men også i at samle fejlhåndtering, caching og adgangskontrol ét sted. Det gør klienterne enklere og gør det muligt at holde services lukkede.

Til gengæld giver BFF'en en ekstra komponent, som skal vedligeholdes. Den bliver også et ekstra fejlpunkt, og caching kan betyde, at klienterne ikke altid får de nyeste data.

Samlet set giver BFF'en mest mening, når flere klienter har forskellige behov for data. Ved én simpel klient, hvor parallelle direkte kald er tilstrækkelige, er fordelene mindre tydelige.