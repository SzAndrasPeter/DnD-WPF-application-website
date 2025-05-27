function toggleDarkMode() {
    document.body.classList.toggle("dark");
}

const scrollTopBtn = document.getElementById("scrollTopBtn");

scrollTopBtn.addEventListener("click", () => {
    window.scrollTo({ top: 0, behavior: "smooth" });
});

window.addEventListener("scroll", () => {
    scrollTopBtn.style.display = window.scrollY > 300 ? "block" : "none";
});

function getModif(score) {
    score = parseInt(score);
    if (score <= 1) return -5;
    if (score <= 3) return -4;
    if (score <= 5) return -3;
    if (score <= 7) return -2;
    if (score <= 9) return -1;
    if (score <= 11) return 0;
    if (score <= 13) return 1;
    if (score <= 15) return 2;
    if (score <= 17) return 3;
    if (score <= 19) return 4;
    return 5;
}

function getLevelFromExperience(xp) {
    xp = parseInt(xp);
    return xp >= 355000 ? 20 :
           xp >= 305000 ? 19 :
           xp >= 265000 ? 18 :
           xp >= 225000 ? 17 :
           xp >= 195000 ? 16 :
           xp >= 165000 ? 15 :
           xp >= 140000 ? 14 :
           xp >= 120000 ? 13 :
           xp >= 100000 ? 12 :
           xp >= 85000  ? 11 :
           xp >= 64000  ? 10 :
           xp >= 48000  ? 9 :
           xp >= 34000  ? 8 :
           xp >= 23000  ? 7 :
           xp >= 14000  ? 6 :
           xp >= 6500   ? 5 :
           xp >= 2700   ? 4 :
           xp >= 900    ? 3 :
           xp >= 300    ? 2 : 1;
}

function getProficiencyBonus(level) {
    level = parseInt(level);
    return level >= 17 ? 6 :
           level >= 13 ? 5 :
           level >= 9  ? 4 :
           level >= 5  ? 3 : 2;
}

function getAlignmentText(alignment1, alignment2) {
    const alignments1 = ["Lawful", "Neutral", "Chaotic"];
    const alignments2 = ["Good", "Neutral", "Evil"];
    const a1 = alignments1[alignment1] || "";
    const a2 = alignments2[alignment2] || "";
    return a1 === "Neutral" && a2 === "Neutral" ? "True Neutral" : `${a1} ${a2}`;

}

let allCharacters = [];

function renderCharacters(characters) {
    const container = document.getElementById("characters");
    container.innerHTML = '';

    for (const parts of characters) {
        const [
            name, experience, race, _class, alignment1, alignment2,
            strength, dexterity, constitution, intelligence, wisdom, charisma, currentHP
        ] = parts;

        const level = getLevelFromExperience(experience);
        const conMod = getModif(constitution);
        const maxHP = 10 + conMod + ((level - 1) * (5 + conMod));
        const alignment = getAlignmentText(parseInt(alignment1), parseInt(alignment2));
        const profBonus = getProficiencyBonus(level);

        const card = document.createElement("div");
        card.className = "card";
        card.innerHTML = `
            <div class="card-content">
                <h2 class="name">${name}</h2>
                <div class="line"></div>
                <p class="alignment">${alignment}</p>
                <p>Race: ${race}</p>
                <p>Class: ${_class}</p>
                <div class="line"></div>
                <p>HP: ${currentHP} / ${maxHP}</p>
                <p>Level: ${level} &nbsp;&nbsp; XP: ${experience}</p>
                <div class="line"></div>
                <div class="stats">
                    <div>STR: ${strength} (${getModif(strength)})</div>
                    <div>DEX: ${dexterity} (${getModif(dexterity)})</div>
                    <div>CON: ${constitution} (${getModif(constitution)})</div>
                    <div>INT: ${intelligence} (${getModif(intelligence)})</div>
                    <div>WIS: ${wisdom} (${getModif(wisdom)})</div>
                    <div>CHA: ${charisma} (${getModif(charisma)})</div>
                </div>
                <div class="proficiency">${profBonus}</div>
            </div>
        `;
        container.appendChild(card);
    }
}

async function loadCharacters() {
    const container = document.getElementById("characters");
    container.innerHTML = '';

    try {
        const response = await fetch("saves/index.json");
        if (!response.ok) throw new Error("No characters found.");

        const characterLines = await response.json();
        allCharacters = characterLines.map(line => line.trim().split(";"));

        renderCharacters(allCharacters);
    } catch (err) {
        console.error("Load error:", err);
        container.innerHTML = "<p>Couldn't load characters.</p>";
    }
}

document.addEventListener("DOMContentLoaded", () => {
    loadCharacters();

    const sortField = document.getElementById("sortField");
    if (sortField) {
        sortField.addEventListener("change", () => {
            const [field, direction] = sortField.value.split("-");
            const sorted = [...allCharacters];

            sorted.sort((a, b) => {
                let aVal, bVal;

                switch (field) {
                    case "name":  aVal = a[0];  bVal = b[0]; break;
                    case "race":  aVal = a[2];  bVal = b[2]; break;
                    case "class": aVal = a[3];  bVal = b[3]; break;
                    case "hp":
                        aVal = parseInt(a[12]);
                        bVal = parseInt(b[12]);
                        break;
                    case "level":
                        aVal = getLevelFromExperience(a[1]);
                        bVal = getLevelFromExperience(b[1]);
                        break;
                }

                if (typeof aVal === "string") {
                    return direction === "asc" ? aVal.localeCompare(bVal) : bVal.localeCompare(aVal);
                } else {
                    return direction === "asc" ? aVal - bVal : bVal - aVal;
                }
            });

            renderCharacters(sorted);
        });
    }
});
