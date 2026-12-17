# Relayverifiering – InsidePressure

**Ansvarig:** Omar Jbari  
**Datum:** 2026-12-17

## Syfte

Verifiera hela dataflödet från ClimateRelay till API:t och dashboarden.

## Förutsättningar

- Backend kördes på `http://localhost:5096`.
- Dashboarden var öppen.
- ClimateRelay för Mac ARM64 användes.

## Genomförande

ClimateRelay startades med följande kommando:

    ./ClimateRelay -type inside-pressure -url "http://localhost:5096/api/measurements/inside/pressure"

Relay-programmet hämtade en lufttrycksmätning och skickade den till API:ts POST-endpoint.

## Faktiskt resultat

ClimateRelay tog emot följande mätning:

- deviceId: inside-pres-bmp180
- type: pressure
- location: inside
- value: 1004.8
- unit: hPa
- timestamp: 2026-12-17T21:30:04+01:00

API:t svarade med `HTTP 201`.

Dashboarden uppdaterades automatiskt och visade `1004.8 hPa`, rätt sensor-ID och rätt tidpunkt.

## Resultat

**GODKÄNT**