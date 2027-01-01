// Convert HH:MM into minutes after midnight
function toMinutes(time) {
    const [hours, minutes] = time.split(":").map(Number);
    return hours * 60 + minutes;
}

// Convert minutes into HH:MM
function toTime(minutes) {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;

    return String(hours).padStart(2, "0") + ":" +
           String(mins).padStart(2, "0");
}

// Convert enum status into readable text
function getStatusName(status) {
    const statuses = ["OnTime", "Delayed", "Cancelled"];

    return typeof status === "number"
        ? statuses[status] ?? "Unknown"
        : status;
}

// Display trains in the table
function displayTrains(trains) {
    const tbody = document.getElementById("trainList");

    tbody.innerHTML = "";

    if (trains.length === 0) {
        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 6;
        cell.textContent = "No trains found.";

        row.appendChild(cell);
        tbody.appendChild(row);
        return;
    }

    trains.forEach(train => {
        const row = document.createElement("tr");

        const values = [
            train.id,
            train.name,
            getStatusName(train.status),
            train.delayMinutes + " min",
            toTime(train.departureMinutes)
        ];

        values.forEach(value => {
            const cell = document.createElement("td");
            cell.textContent = value;
            row.appendChild(cell);
        });

        const actions = document.createElement("td");

        const updateButton = document.createElement("button");
        updateButton.textContent = "Update";
        updateButton.onclick = () => updateStatus(train.id);

        const deleteButton = document.createElement("button");
        deleteButton.textContent = "Delete";
        deleteButton.onclick = () => deleteTrain(train.id);

        actions.appendChild(updateButton);
        actions.appendChild(deleteButton);

        row.appendChild(actions);
        tbody.appendChild(row);
    });
}

// Get all trains
async function loadTrains() {
    try {
        const trains = await api("/api/trains");
        displayTrains(trains);
    } catch (error) {
        showMessage(error.message, true);
    }
}

// Add a new train
async function addTrain() {
    const id = document.getElementById("trainId").value.trim();
    const name = document.getElementById("trainName").value.trim();
    const departure = document.getElementById("departure").value;

    if (!id || !name || !departure) {
        showMessage("Please fill all fields.", true);
        return;
    }

    const train = {
        id: id,
        name: name,
        status: 0,
        delayMinutes: 0,
        departureMinutes: toMinutes(departure)
    };

    try {
        await api("/api/trains", "POST", train);

        document.getElementById("trainId").value = "";
        document.getElementById("trainName").value = "";
        document.getElementById("departure").value = "";

        await loadTrains();

        showMessage("Train added successfully.", false);

    } catch (error) {
        showMessage(error.message, true);
    }
}

// Delete a train
async function deleteTrain(id) {
    if (!confirm("Delete train " + id + "?")) {
        return;
    }

    try {
        await api(
            "/api/trains/" + encodeURIComponent(id),
            "DELETE"
        );

        await loadTrains();

        showMessage("Train deleted successfully.", false);

    } catch (error) {
        showMessage(error.message, true);
    }
}

// Update train status
async function updateStatus(id) {
    const status = prompt(
        "Enter status: OnTime, Delayed, Cancelled"
    );

    if (status === null) return;

    const validStatuses = ["ontime", "delayed", "cancelled"];

    if (!validStatuses.includes(status.trim().toLowerCase())) {
        showMessage("Invalid train status.", true);
        return;
    }

    const delay = prompt("Enter delay in minutes:", "0");

    if (delay === null) return;

    const delayMinutes = Number(delay);

    if (!Number.isInteger(delayMinutes) || delayMinutes < 0) {
        showMessage("Enter a valid delay in minutes.", true);
        return;
    }

    try {
        await api(
            "/api/trains/" + encodeURIComponent(id) + "/status",
            "POST",
            {
                status: status.trim(),
                delayMinutes: delayMinutes
            }
        );

        await loadTrains();

        showMessage("Train status updated successfully.", false);

    } catch (error) {
        showMessage(error.message, true);
    }
}

// Merge Sort by delay
async function sortDelay() {
    try {
        const trains = await api("/api/trains/sort/delay");

        displayTrains(trains);

        showMessage("Trains sorted by delay.", false);

    } catch (error) {
        showMessage(error.message, true);
    }
}

// Merge Sort by departure time
async function sortDeparture() {
    try {
        const trains = await api("/api/trains/sort/departure");

        displayTrains(trains);

        showMessage("Trains sorted by departure time.", false);

    } catch (error) {
        showMessage(error.message, true);
    }
}

// Binary Search by departure time
async function searchTrain() {
    const time = document.getElementById("searchTime").value;

    if (!time) {
        showMessage("Select departure time.", true);
        return;
    }

    const minutes = toMinutes(time);

    try {
        const result = await api(
            "/api/trains/search/departure?minutes=" + minutes
        );

        displayTrains([result.train]);

        showMessage("Train found successfully.", false);

    } catch (error) {
        showMessage(error.message, true);
    }
}

// Undo last status change
async function undoChange() {
    try {
        const result = await api("/api/undo", "POST");

        await loadTrains();

        showMessage(result.message, false);

    } catch (error) {
        showMessage(error.message, true);
    }
}