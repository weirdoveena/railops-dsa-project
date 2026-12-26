// Platforms page (member 153)

// Draws the 3 platforms and the waiting queue.
async function loadPlatforms() {
    try {
        const data = await api("/api/platforms");

        const box = document.getElementById("platformList");
        box.innerHTML = "";

        for (let i = 0; i < data.platforms.length; i++) {
            const p = data.platforms[i];

            const card = document.createElement("div");
            card.className = "card";

            const title = document.createElement("b");
            title.textContent = "Platform " + p.number + ": ";
            card.appendChild(title);

            const info = document.createElement("span");
            if (p.isFree) {
                info.textContent = "free";
            } else {
                info.textContent = "occupied by " + p.trainId;
            }
            card.appendChild(info);

            if (!p.isFree) {
                card.appendChild(document.createElement("br"));
                const button = document.createElement("button");
                button.textContent = "Release";
                button.onclick = function () {
                    releasePlatform(p.number);
                };
                card.appendChild(button);
            }

            box.appendChild(card);
        }

        const list = document.getElementById("waitingList");
        list.innerHTML = "";

        if (data.waiting.length === 0) {
            const li = document.createElement("li");
            li.textContent = "No trains waiting";
            list.appendChild(li);
        } else {
            for (let i = 0; i < data.waiting.length; i++) {
                const li = document.createElement("li");
                li.textContent = data.waiting[i];
                list.appendChild(li);
            }
        }
    } catch (e) {
        showMessage(e.message, true);
    }
}

// Draws the latest 10 notifications.
async function loadNotifications() {
    try {
        const items = await api("/api/notifications?count=10");

        const list = document.getElementById("notificationList");
        list.innerHTML = "";

        if (items.length === 0) {
            const li = document.createElement("li");
            li.textContent = "No notifications yet";
            list.appendChild(li);
        }

        for (let i = 0; i < items.length; i++) {
            const li = document.createElement("li");
            li.textContent = items[i];
            list.appendChild(li);
        }
    } catch (e) {
        showMessage(e.message, true);
    }
}

// A train arrives (button click).
async function arriveTrain() {
    const input = document.getElementById("trainId");
    try {
        const result = await api("/api/platforms/arrive", "POST", { trainId: input.value });
        showMessage(result.message, false);
        input.value = "";
    } catch (e) {
        showMessage(e.message, true);
    }
    loadPlatforms();
    loadNotifications();
}

// A train leaves a platform (button click).
async function releasePlatform(number) {
    try {
        const result = await api("/api/platforms/" + number + "/release", "POST");
        showMessage(result.message, false);
    } catch (e) {
        showMessage(e.message, true);
    }
    loadPlatforms();
    loadNotifications();
}

// Undo the last train status change (button click).
async function undoLast() {
    try {
        const result = await api("/api/undo", "POST");
        showMessage(result.message, false);
    } catch (e) {
        showMessage(e.message, true);
    }
    loadNotifications();
}

// Runs when the page opens.
loadPlatforms();
loadNotifications();
setInterval(loadNotifications, 5000);   // refresh the notifications every 5 seconds