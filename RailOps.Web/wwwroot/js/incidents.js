
// Incident Management page (member 123)

// Load and display pending incidents.
async function loadPendingIncidents() {
    try {
        const incidents = await api("/api/incidents/pending");
        const box = document.getElementById("pendingList");
        box.innerHTML = "";

        if (incidents.length === 0) {
            box.textContent = "No pending incidents.";
            return;
        }

        for (let i = 0; i < incidents.length; i++) {
            const incident = incidents[i];

            const card = document.createElement("div");
            card.className = "card";

            const title = document.createElement("b");
            title.textContent = "Incident #" + incident.id;
            card.appendChild(title);

            const details = document.createElement("p");
            details.textContent =
                "Train: " + incident.trainId +
                " | Description: " + incident.description +
                " | Severity: " + incident.severity +
                " | Status: " + incident.status;

            card.appendChild(details);
            box.appendChild(card);
        }
    } catch (e) {
        showMessage(e.message, true);
    }
}

// Load the highest-priority pending incident.
async function loadNextIncident() {
    const box = document.getElementById("nextIncident");

    try {
        const incident = await api("/api/incidents/next");

        box.textContent =
            "Incident #" + incident.id +
            " | Train: " + incident.trainId +
            " | Description: " + incident.description +
            " | Severity: " + incident.severity;
    } catch (e) {
        box.textContent = "No pending incidents.";
    }
}

// Report a new incident.
async function reportIncident() {
    const trainId = document.getElementById("trainId").value.trim();
    const description = document.getElementById("description").value.trim();
    const severity = parseInt(
        document.getElementById("severity").value
    );

    if (!trainId || !description) {
        showMessage("Please enter the train ID and description.", true);
        return;
    }

    try {
        const incident = await api("/api/incidents", "POST", {
            trainId: trainId,
            description: description,
            severity: severity
        });

        showMessage(
            "Incident #" + incident.id + " reported successfully.",
            false
        );

        document.getElementById("trainId").value = "";
        document.getElementById("description").value = "";

        loadPendingIncidents();
        loadNextIncident();
        loadResolvedIncidents();
    } catch (e) {
        showMessage(e.message, true);
    }
}

// Handle the highest-priority pending incident.
async function handleNextIncident() {
    try {
        const incident = await api(
            "/api/incidents/handle-next",
            "POST"
        );

        showMessage(
            "Incident #" + incident.id + " resolved successfully.",
            false
        );

        loadPendingIncidents();
        loadNextIncident();
        loadResolvedIncidents();
    } catch (e) {
        showMessage(e.message, true);
    }
}

// Load and display resolved incidents.
async function loadResolvedIncidents() {
    try {
        const incidents = await api("/api/incidents/resolved");
        const box = document.getElementById("resolvedList");
        box.innerHTML = "";

        if (incidents.length === 0) {
            box.textContent = "No resolved incidents yet.";
            return;
        }

        for (let i = 0; i < incidents.length; i++) {
            const incident = incidents[i];

            const card = document.createElement("div");
            card.className = "card";

            const details = document.createElement("p");
            details.textContent =
                "Incident #" + incident.id +
                " | Train: " + incident.trainId +
                " | Description: " + incident.description +
                " | Severity: " + incident.severity +
                " | Status: " + incident.status;

            card.appendChild(details);
            box.appendChild(card);
        }
    } catch (e) {
        showMessage(e.message, true);
    }
}

// Load all incident information when the page opens.
loadPendingIncidents();
loadNextIncident();
loadResolvedIncidents();
