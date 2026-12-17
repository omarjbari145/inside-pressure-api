const API_URL = "/api/measurements/inside/pressure/latest";

function element(id) {
    return document.getElementById(id);
}

function showError(message) {
    element("pressure-value").textContent = "--";
    element("pressure-device").textContent = "Sensor: --";
    element("pressure-time").textContent = "--";
    element("pressure-status").textContent = message;
    element("pressure-status").className = "card-status error";
}

async function fetchPressure() {
    try {
        const response = await fetch(API_URL);

        element("connection-status").className = "connection online";
        element("connection-label").textContent = "API anslutet";

        if (response.status === 404) {
            showError("Ingen mätning finns ännu");
            return;
        }

        if (!response.ok) {
            showError("API-fel: " + response.status);
            return;
        }

        const data = await response.json();

        element("pressure-value").textContent = data.value;
        element("pressure-unit").textContent = data.unit;

        element("pressure-device").textContent =
            "Sensor: " + data.deviceId;

        element("pressure-time").textContent =
            "Mättid: " + new Date(data.timestamp)
                .toLocaleString("sv-SE");

        element("pressure-status").textContent =
            "Senaste mätningen hämtad";

        element("pressure-status").className =
            "card-status success";

    } catch (error) {
        showError("Kunde inte nå API");

        element("connection-status").className =
            "connection offline";

        element("connection-label").textContent =
            "API frånkopplat";
    } finally {
        element("last-refresh").textContent =
            "Senaste kontroll: " +
            new Date().toLocaleTimeString("sv-SE");
    }
}

fetchPressure();
setInterval(fetchPressure, 5000);