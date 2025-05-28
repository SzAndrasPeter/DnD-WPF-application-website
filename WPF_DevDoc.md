# DnDHelperWPF - Developer Documentation

## Overview

DnDHelperWPF is a WPF-based character management tool for Dungeons & Dragons 5e. The project is organized around multiple windows that interact through a central `Character` class (from `DnDHelperLib`) and serialized data files.

---

## Project Structure

```
DnDHelperWPF/
├── MainWindow.xaml / .cs
├── LoadCharacterWindow.xaml / .cs
├── CreateCharacterWindow1.xaml / .cs
├── CreateCharacterWindow2.xaml / .cs
├── CreateCharacterWindow3.xaml / .cs
├── CharacterPage.xaml / .cs
├── RollDialog.xaml / .cs
├── DnDHelperLib/
│ └── Character.cs
└── saves/
    └── index.json
```

---

## Core Logic

### Character Class (`DnDHelperLib.Character`)
Handles:
- Ability scores and modifiers
- HP, XP, and level
- Saving/loading character data
- Performing skill checks

---

## Window Flow

### MainWindow
Entry point. Buttons:
- **Create** → `CreateCharacterWindow1`
- **Load** → `LoadCharacterWindow`

---

### CreateCharacterWindow1 → 2 → 3

- Each window collects part of the character data.
- Data is passed along until the final character is fully instantiated.
- Then, `CharacterPage` is launched with the new character.

---

### LoadCharacterWindow

- Allows the user to select a file and load a `Character` object.
- Navigates directly to `CharacterPage`.

---

### CharacterPage

Displays all character data and offers buttons for:
- Heal/Damage
- Add XP
- Save/Delete
- Roll
- Go back to the Main Menu

Each action manipulates the `Character` object and updates the UI.

---

### RollDialog

Uses `RadioButton` logic to toggle between:
- Dice rolls (with built-in logic)
- Skill checks (calls `character.SkillCheck(statID)`)

Supported dice:
- D4, D6, D8, D10, D12, D20, D100, and Coin

---

## Data Management

- Characters are serialized/deserialized (likely to JSON or binary).
- Each character’s file contains all attributes needed for recreation.

---

## UI Design

- Dark theme via XAML styles (`#FF1E1E1E` background)
- `Segoe UI` font throughout
- Layout uses `StackPanel`, `WrapPanel` for responsiveness
- Controls organized with clear margin and padding values

---

## Extensibility

### To Add New Features:

- **New Dice**: Add button in `RollDialog.xaml` and case in `.cs`
- **Skills**: Update `SkillButton_Click` and add to UI
- **Inventory/Spells**: Extend `Character` and `CharacterPage` logic

### Reusable Patterns:
- Pass `Character` as constructor argument to windows that need it
- Update UI with changes immediately after state mutation
- Always validate user input before updating character state

---

## Tools

- Built with **.NET** (WPF)
- `System.Windows`, `System.IO`, standard WPF libraries

---

## Notes

- `Random.Shared.Next(1, max+1)` used for dice rolling
- Close behavior in dialogs is always `this.Close();` after action

---

## All rights belong to the MenoBohocok developer team