# Character Card Viewer - User Guide

Welcome to the Character Card Viewer! This web application allows you to view and interact with detailed character cards for tabletop RPGs like Dungeons & Dragons.

---

## Features

- Responsive and mobile-friendly character card layout
- Dark mode toggle for eye comfort
- Scroll-to-top button for quick navigation
- Sorting controls to organize characters by key stats
- Visual display of character stats, levels, HP, and modifiers
- Proficiency bonus displayed in a floating badge

---

## Getting Started

1. **Open the Web App**  
   Visit the site or open the `index.html` file in your browser.

2. **Viewing Characters**  
   All saved character cards will be loaded automatically from the `saves/index.json` file.

3. **Navigating the Interface**
   - Use the **dark mode toggle** in the top navigation bar.
   - Use the **scroll-to-top arrow** in the top-left corner to quickly return to the top of the page.
   - Use the **sorting dropdown** to reorder cards by:
     - Name (A–Z / Z–A)
     - Race
     - Class
     - HP
     - Level

4. **Understanding the Card Layout**
   Each character card includes:
   - **Name** (top)
   - **Alignment**
   - **Race** and **Class**
   - **Current / Max HP**
   - **Level & XP**
   - **Six Stats** (STR, DEX, CON, INT, WIS, CHA) with modifiers in parentheses
   - **Proficiency Bonus** displayed in an oval badge at the bottom center

---

## File Format

The app reads characters from a file at `saves/index.json`. Each line should contain semicolon-separated fields:

```
Name;XP;Race;Class;Alignment1;Alignment2;STR;DEX;CON;INT;WIS;CHA;CurrentHP
```

Example:
```
Aria;5000;Elf;Rogue;2;1;12;18;14;10;11;13;32
```

---

## Troubleshooting

- If no characters are displayed, ensure the `saves/index.json` file exists and is properly formatted.
- Ensure all character stats are integers and fields are separated by semicolons (`;`).

---

## Need Help?

If you're having trouble using the site, try fixing it in the WPF application or contact your developer or consult the technical documentation.

---

## All rights belong to the MenoBohocok developer team