# DnDHelperWPF - User Documentation

## Overview

DnDHelperWPF is a desktop application for managing Dungeons & Dragons characters. It allows users to create, load, save, delete, and interact with characters, including performing dice rolls, skill checks, applying damage or healing, and adding experience points.

---

## Navigation

### Main Menu

Upon launching the app, you are presented with two options:

- **Create Character** – Start building a new character.
- **Load Character** – Load an existing character from a saved file.

---

## Creating a Character

Character creation is split across three windows:

### 1 CreateCharacterWindow1

Here, enter the basic character information:

- **Name**
- **Race**
- **Class**

Press **Next** to proceed or **Back** to return to the Main Menu.

---

### 2, CreateCharacterWindow2

Allocate attribute points to six ability scores:

- **STR** (Strength)
- **DEX** (Dexterity)
- **CON** (Constitution)
- **INT** (Intelligence)
- **WIS** (Wisdom)
- **CHA** (Charisma)

Use increment/decrement buttons to adjust the values. Press **Next** when finished.

---

### 3, CreateCharacterWindow3

This is the final confirmation screen. Review your character’s stats and information. Click **Finish** to move to the **Character Page**.

---

## Loading a Character

Click **Load Character** from the Main Menu to open the `LoadCharacterWindow`. Select a character file to continue. This will open the **Character Page** with that character loaded.

---

## Character Page

This is the main interface for interacting with your character.

### Character Info Display

- Shows character name, class, race, and all six ability scores.
- Displays HP (hit points), XP (experience points), and level.

---

### Actions

- **Heal/Damage**: Apply healing or damage to the character’s HP.
- **Save**: Save current character data to file.
- **Delete**: Remove the character file.
- **Add XP**: Increase character experience.
- **Roll**: Opens a dialog to roll dice or perform a skill check.
- **Main Menu**: Return to the main menu (progress is lost unless saved).

---

## Roll Dialog

Clicking **Roll** opens a new window (`RollDialog`) where you can choose between:

### Dice Mode

Select a dice type:
- D4, D6, D8, D10, D12, D20, D100, or **Coin** flip.

You’ll get a result in a pop-up window, e.g., “You rolled a 14 on a D20.”

### Skill Check Mode

Select an ability:
- STR, DEX, CON, INT, WIS, CHA

Performs a skill check using the relevant stat and displays the result.

---

## Saving and Deleting

- **Save** overwrites or creates a file in the designated save location.
- **Delete** permanently removes the character’s file after confirmation.

---

## Exiting

Return to the **Main Menu** anytime. Remember to **Save** your character if you want to keep your changes.

---

## All rights belong to the MenoBohocok developer team