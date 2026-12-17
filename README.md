# InsidePressure – lufttryck inomhus

## Ansvarig

Omar Jbari – InsidePressure.

## Beskrivning

Projektet är byggt i C# med ASP.NET Core. Systemet tar emot, validerar, lagrar och visar mätningar av lufttryck inomhus.

## Systemöversikt

Dataflödet är:

Sensor → MQTT → ClimateRelay → API → Service → Repository → Dashboard

InsidePressure-modulen innehåller:

- Models för inkommande data och API-svar.
- Endpoints för att ta emot och hämta mätningar.
- Service för validering och bearbetning.
- Repository för lagring.
- Dashboard byggd med HTML, CSS och JavaScript.

## Endpoint-adresser

### Ta emot en lufttrycksmätning

POST `/api/measurements/inside/pressure`

Ett godkänt anrop ger status `201 Created`.

### Hämta den senaste mätningen

GET `/api/measurements/inside/pressure/latest`

Anropet ger:

- `200 OK` om en mätning finns.
- `404 Not Found` om ingen mätning finns.

## Validering

API:t kontrollerar att:

- `deviceId` är angivet och inte bara innehåller blanksteg.
- `type` är `pressure`.
- `location` är `inside`.
- `value` är ett giltigt och ändligt tal.
- `unit` är `hPa`.
- `timestamp` är giltig och innehåller tidszonsinformation.

Felaktig indata ger status `400 Bad Request` och sparas inte.

## Starta backend och dashboard

Projektet kräver .NET 11 SDK.

Öppna en terminal i projektmappen och kör:

    dotnet run

När applikationen har startat öppnar du:

    http://localhost:5096

Dashboarden hämtar automatiskt den senaste mätningen från API:t var femte sekund.

## Starta ClimateRelay på Mac med Apple-chip

Packa upp filen `climate-relay-osx-arm64.zip`.

Öppna en terminal i den uppackade mappen och kör:

    ./ClimateRelay -type inside-pressure -url "http://localhost:5096/api/measurements/inside/pressure"

ClimateRelay hämtar mätdata från MQTT och skickar den till API:t.

## Testfall

Dokumenterade testfall finns i:

`docs/InsidePressureTestCases.md`

Följande har verifierats:

- En giltig mätning accepteras och visas i dashboarden.
- En felaktig mätenhet avvisas med status 400.
- Felaktig data förändrar inte den senaste giltiga mätningen.
- Avsaknad av mätningar hanteras utan serverfel.
- ClimateRelay kan skicka mätdata till API:t.
- Dashboarden uppdateras automatiskt med relay-värdet.

## Tekniska val

- ASP.NET Core Minimal API.
- Tydligt avgränsad InsidePressure-modul.
- Dependency injection för service och repository.
- In-memory repository för enkel lokal lagring.
- HTML, CSS och JavaScript för dashboarden.
- Automatisk uppdatering var femte sekund.
- HTTP för lokal utveckling.

## AI-användning

AI användes som stöd för kodstruktur, felsökning, dashboard, validering och dokumentation.

Resultatet kontrollerades genom att:

- Bygga projektet med `dotnet build`.
- Testa endpoints med curl.
- Kontrollera giltig och ogiltig indata.
- Köra ClimateRelay mot API:t.
- Kontrollera att dashboarden visade rätt värde.

## Kända begränsningar

- Mätningen lagras endast i minnet.
- Sparad data försvinner när applikationen startas om.
- CORS är öppet för lokal utveckling.
- Lösningen använder inte en permanent databas.