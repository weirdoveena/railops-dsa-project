// Shared helpers used by every page.

// Sends a request to the server and returns the answer as an object.
// If the server says something went wrong, it throws an Error with the message.
async function api(path, method, body) {
    const options = { method: method || "GET", headers: {} };

    if (body !== undefined) {
        options.headers["Content-Type"] = "application/json";
        options.body = JSON.stringify(body);
    }

    const response = await fetch(path, options);
    const text = await response.text();

    let data = null;
    try {
        data = JSON.parse(text);
    } catch (e) {
        data = null;
    }

    if (!response.ok) {
        let message = "Request failed (" + response.status + ")";
        if (data && data.message) {
            message = data.message;
        }
        throw new Error(message);
    }
    return data;
}

// Shows a green message (isError = false) or a red one (isError = true)
// in the element with id="message".
function showMessage(text, isError) {
    const box = document.getElementById("message");
    if (!box) {
        return;
    }
    box.textContent = text;
    box.className = isError ? "error" : "ok";
}

// Puts the navigation bar at the top of the page.
function renderNav() {
    const pages = [
        { name: "Home", link: "/index.html" },
        { name: "Trains", link: "/trains.html" },
        { name: "Incidents", link: "/incidents.html" },
        { name: "Platforms", link: "/platforms.html" },
        { name: "Routing", link: "/routing.html" }
    ];

    const nav = document.createElement("nav");
    const path = window.location.pathname;

    for (let i = 0; i < pages.length; i++) {
        const a = document.createElement("a");
        a.href = pages[i].link;
        a.textContent = pages[i].name;
        const isHome = pages[i].link === "/index.html" && path === "/";
        if (path === pages[i].link || isHome) {
            a.className = "active";
        }
        nav.appendChild(a);
    }
    document.body.insertBefore(nav, document.body.firstChild);
}