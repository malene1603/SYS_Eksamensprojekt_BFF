# Design Decisions

Her beskrives de vigtigste designvalg, antagelser og afgrænsninger i projektet. Formålet er at gøre det tydeligt, hvilke valg der ligger bag løsningen, og hvilke forhold der har betydning for resultaterne.

## Hypoteser

Projektet tager udgangspunkt i fem hypoteser, som undersøges gennem implementering og målinger.

| Hypotese              | Forventning                                                                                                                         |
| --------------------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| H1 – Sequential calls | BFF'en giver lavere svartid end sekventielle direkte klientkald, fordi klienten kun skal foretage ét kald.                          |
| H2 – Parallel calls   | BFF'en er ikke nødvendigvis hurtigere end parallelle direkte klientkald, men kan reducere mængden af data, der sendes til klienten. |
| H3 – Error handling   | BFF'en kan samle timeout og fallback ét sted, mens direkte klientkald kræver, at logikken håndteres i klienten.                     |
| H4 – Security         | BFF'en giver mulighed for at samle adgangskontrol og begrænse, hvilke services klienterne kan tilgå direkte.                        |
| H5 – Caching          | Caching kan reducere svartiden, men betyder også, at klienten i en periode kan modtage forældede data.                              |

## Antagelser

### Netværksmodel

ClientSim simulerer netværksforsinkelse mellem klienten og backend'en med enten 0 eller 100 ms pr. kald.

Forsinkelsen er lagt mellem klienten og backend'en for at vise forskellen på at hente data over et langsommere netværk og kommunikationen mellem services.

Forsøget tager kun højde for selve forsinkelsen og ikke andre forhold, der kan påvirke netværkets hastighed.

### Lokal afvikling

Alle komponenter kører lokalt på samme maskine via Docker. Derfor skal svartiderne ses som en sammenligning af de forskellige løsninger og ikke som svartider, man nødvendigvis ville få i et rigtigt produktionsmiljø.

### Målinger

Målingerne udføres med 100 gennemløb pr. scenarie. Ved fejlscenarier anvendes 30 gennemløb. De første fem gennemløb bruges som opvarmning og indgår ikke i resultaterne.

Resultaterne sammenlignes blandt andet ved hjælp af median og p95. Medianen viser den typiske svartid, mens p95 viser, hvor lang tid de langsommere forespørgsler tager.

### Test data

Projektet bruger in-memory testdata med 24 arrangementer og 4 lokaler. Der bruges de samme testdata i alle forsøg, så resultaterne kan sammenlignes.

Der anvendes ikke en rigtig database.

### Authentication

Det er BFF'en, der står for validering af JWT-tokens og kontrol af brugerroller. EventService og VenueService har ikke deres egen autentificering.

JWT-nøglen konfigureres via `.env`.

### Failure simulation

Fejl og forsinkelser i services simuleres gennem miljøvariabler og ved at stoppe services med Docker Compose.

Det gør det muligt at undersøge, hvordan klienterne og BFF'en reagerer, når en service bliver langsom eller utilgængelig.

### Caching

Ved cache målingerne er behandlingstiden i de bagvedliggende services sat til 100 ms for at gøre forskellen mellem caching slået til og fra tydeligere.

Arrangementer caches i 30 sekunder, og lokaler caches i 60 sekunder. Tilmeldinger caches ikke.

Cachetiderne er valgt til forsøget og skal ikke ses som anbefalede cachetider til en produktionsløsning. Arrangementer og lokaler ændres typisk ikke særlig ofte og kunne derfor muligvis caches i længere tid.

### Separate DTOs

BFF'en, ClientSim og services har deres egne DTO'er og kontrakter. Der deles altså ikke fælles modeller mellem projekterne.

Det giver en vis duplikering, men betyder også, at de enkelte komponenter kan ændre deres interne modeller uden nødvendigvis at påvirke de andre. Men kunne måske med fordel være lavet med delte modeller.

### Timeouts og fallback

Der skelnes der mellem de data der er nødvendige og de data der bare er supplerende:

- Arrangementer er nødvendige for både mobil- og dashboard-visningen. Hvis EventService ikke svarer inden for timeouten på 1000 ms, returneres en 503-fejl.
- Lokaler og tilmeldinger er supplerende data i dashboardet. Hvis de ikke kan hentes inden for timeouten på 500 ms, returneres svaret som delvist med manglende data markeret.
- Lokaler er også supplerende data i mobilvisningen. Hvis VenueService ikke svarer inden for timeouten på 500 ms, returneres programmet stadig, men uden de manglende lokaler.

## Scope og begrænsninger

Projektet er afgrænset til at undersøge forskellen mellem direkte klientkald og en Backend-for-Frontend.

Følgende er ikke en del af projektet:

- Rigtige brugergrænseflader til mobilapp og dashboard.
- En database – der anvendes in-memory testdata.
- Belastningstest med mange samtidige brugere.
- Et eksternt login-system.
- Test af netværksforhold ud over den simulerede forsinkelse.
- En fuld produktionsopsætning med flere servere.

Projektet fokuserer primært på læsekald. Den eneste skriveoperation, der bruges i forsøget, er opdatering af et lokales kapacitet. Den bruges til at demonstrere caching og risikoen for forældede data.
