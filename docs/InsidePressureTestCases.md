# Testfallsbeskrivningar – InsidePressure

Ansvarig: Omar Jbari  
Mätområde: Lufttryck inomhus  
Testdatum: 2026-12-17

## Testfall 1 – Giltig lufttrycksmätning

### Syfte
Verifiera att en giltig lufttrycksmätning accepteras, sparas, hämtas och visas i dashboarden.

### Förutsättningar och testdata
API:t körs på http://localhost:5096.

- deviceId: pressure-inside-01
- type: pressure
- location: inside
- value: 1013.25
- unit: hPa
- timestamp: 2026-12-17T21:07:00+01:00

### Genomförandesteg
1. Skicka mätningen med POST till /api/measurements/inside/pressure.
2. Hämta senaste mätningen med GET från /api/measurements/inside/pressure/latest.
3. Kontrollera dashboarden efter högst fem sekunder.

### Förväntat resultat
POST ger 201 Created och GET ger 200 OK. Dashboarden visar 1013.25 hPa med rätt sensor och tidpunkt.

### Faktiskt resultat
Mätningen accepterades och kunde hämtas. Dashboarden visade 1013.25 hPa, sensorn pressure-inside-01 och rätt tidpunkt.

Resultat: GODKÄNT

---

## Testfall 2 – Ogiltig mätenhet

### Syfte
Verifiera att felaktig indata avvisas och inte förändrar den senaste giltiga mätningen.

### Förutsättningar och testdata
Den giltiga mätningen 1013.25 hPa finns sparad.

- deviceId: pressure-inside-02
- type: pressure
- location: inside
- value: 9999
- unit: Pa
- timestamp: 2026-12-17T21:10:00+01:00

### Genomförandesteg
1. Skicka mätningen med POST till /api/measurements/inside/pressure.
2. Kontrollera API-svaret.
3. Kontrollera att dashboardens tidigare mätning är oförändrad.

### Förväntat resultat
API:t ger 400 Bad Request med ett begripligt felmeddelande. Den felaktiga mätningen sparas inte och dashboarden fortsätter visa 1013.25 hPa.

### Faktiskt resultat
API:t gav status 400 med meddelandet "Unit måste vara hPa för lufttryck." Dashboarden fortsatte visa 1013.25 hPa.

Resultat: GODKÄNT