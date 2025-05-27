function toggleDarkMode() {
    document.body.classList.toggle("dark");
}

async function loadCharacters() {
    const container = document.getElementById("characters");
    container.innerHTML = '';

    try {
        const response = await fetch("saves/index.json");
        if (!response.ok) throw new Error("Nem sikerült lekérni a fájlneveket.");
        const fileNames = await response.json();

        for (const fileName of fileNames) {
            const res = await fetch(`/saves/${fileName}`);
            if (!res.ok) {
                console.warn(`Nem sikerült betölteni a ${fileName} fájlt.`);
                continue;
            }
            const text = await res.text();
            const parts = text.trim().split(";");

        const [
            name,
            experience,
            race,
            _class,
            alignment1,
            alignment2,
            strength,
            dexterity,
            constitution,
            intelligence,
            wisdom,
            charisma,
            currentHP
        ] = parts;

        const card = document.createElement("div");
        card.className = "card";
        card.innerHTML = `
            <h3>${name}</h3>
            <p><strong>Race:</strong> ${race}</p>
            <p><strong>Class:</strong> ${_class}</p>
            <p><strong>XP:</strong> ${experience}</p>
            <p><strong>STR:</strong> ${strength}, <strong>DEX:</strong> ${dexterity}</p>
            <p><strong>CON:</strong> ${constitution}, <strong>INT:</strong> ${intelligence}</p>
            <p><strong>WIS:</strong> ${wisdom}, <strong>CHA:</strong> ${charisma}</p>
            <p><strong>Current HP:</strong> ${currentHP}</p>
        `;
        container.appendChild(card);
    }

    } catch (err) {
        console.error("Betöltési hiba:", err);
        container.innerHTML = "<p>Nem sikerült betölteni a karaktereket.</p>";
    }
}

document.getElementById("Load");