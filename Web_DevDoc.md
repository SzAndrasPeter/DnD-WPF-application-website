# Character Card Viewer - Developer Guide

This documentation covers the structure, logic, and customization details of the Character Card Viewer web application.

---

## Project Structure

```
project-root/
│
├── index.html              # Main HTML file
├── index.js                # Core JavaScript logic
├── styles.css              # Styling for the page
└── saves/
    └── index.json          # Character data file (array of strings)
```

---

## Data Format

Each line in `saves/index.json` is a semicolon-separated string representing one character:

```
Name;XP;Race;Class;Alignment1;Alignment2;STR;DEX;CON;INT;WIS;CHA;CurrentHP
```

- `Alignment1` is index: [0 = Lawful, 1 = Neutral, 2 = Chaotic]
- `Alignment2` is index: [0 = Good, 1 = Neutral, 2 = Evil]

---

## Core Functions (in `index.js`)

### Utility Functions

```js
function getModif(score) { ... }
function getLevelFromExperience(xp) { ... }
function getProficiencyBonus(level) { ... }
function getAlignmentText(al1, al2) { ... }
```

### Main Logic

- `loadCharacters()`: Fetches and renders all cards.
- `scrollTopBtn`: Scroll-to-top functionality.
- `toggleDarkMode()`: Theme switcher.
- `sortCharacters(by, asc)`: Sorts cards based on selected attribute.

---

## Customization

### Adding New Characters

1. Open the WPF application
2. Add new entries using stylish, user-friendly windows.
3. Save and refresh the browser.

### Changing Card Design

Edit styles in `styles.css`, particularly:

```css
.card, .card-content, .stats, .proficiency { ... }
```

### Sorting Controls

Sort buttons are rendered dynamically and use `sortCharacters(by, asc)`.

```js
sortCharacters("name", true); // A–Z
sortCharacters("hp", false);  // HP High–Low
```

---

## Responsive Design

The `.characters` container uses flexbox to wrap cards. Adjust spacing with:

```css
.characters {
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    gap: 1rem;
}
```

---

## Testing & Debugging

- Use browser console (`F12`) to trace JS errors.
- Validate JSON formatting.
- Use pre-written tests to verify correct operation.

---

## Notes

- No backend required; all data is static.
- Works offline if opened via local file or served with a static server.
- Extendable with local storage or server-side API if needed.

---

## Contact

For collaboration or issues, contact the project maintainer or submit improvements to the source repository.

## All rights belong to the MenoBohocok developer team