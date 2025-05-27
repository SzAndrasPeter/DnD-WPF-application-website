# Test Documentation

## 1. Unit Tests - Character Class

### Test Suite Overview
| Test Category       | Test Count | Coverage Summary                  |
|---------------------|------------|-----------------------------------|
| Level Calculation   | 7          | Tests all level thresholds        |
| Proficiency Bonus   | 7          | Covers all prof bonus tiers       |
| Ability Modifiers   | 20         | Tests all ability score values    |
| Hit Points          | 4          | Tests HP calculation logic        |
| Alignment System    | 8          | Tests all alignment combinations  |
| Save/Load System    | 1          | Tests character persistence       |
| Combat System       | 4          | Damage and healing mechanics      |
| Experience System   | 4          | Level progression through XP      |


## Detailed Test Cases

### 1. Level Calculation Tests
| Test ID | Input XP | Expected Level | Status | Notes                          |
|---------|----------|----------------|--------|--------------------------------|
| LVL-001 | 325      | 2              | PASS   | Low-level threshold            |
| LVL-002 | 18042    | 6              | PASS   | Mid-level calculation          |
| LVL-003 | 6500     | 5              | PASS   | Exact level threshold          |
| LVL-004 | 6501     | 5              | PASS   | Just above threshold           |
| LVL-005 | 6499     | 4              | PASS   | Just below threshold           |
| LVL-006 | 200      | 1              | PASS   | Minimum level                  |
| LVL-007 | 195999   | 16             | PASS   | High-level calculation         |

### 2. Proficiency Bonus Tests
| Test ID | Input XP | Expected Bonus | Status | Notes                          |
|---------|----------|----------------|--------|--------------------------------|
| PROF-01 | 325      | +2             | PASS   | Matches level 2                |
| PROF-02 | 18042    | +3             | PASS   | Matches level 6                |
| PROF-03 | 6500     | +3             | PASS   | Matches level 5                |
| PROF-04 | 6501     | +3             | PASS   | Consistent with level          |
| PROF-05 | 6499     | +2             | PASS   | Matches level 4                |
| PROF-06 | 200      | +2             | PASS   | Matches level 1                |
| PROF-07 | 195999   | +5             | PASS   | Matches level 16               |

### 3. Ability Modifier Tests
| Test ID | Ability Score | Expected Modifier | Status |
|---------|---------------|--------------------|--------|
| MOD-001 | 1             | -5                 | PASS   |
| MOD-002 | 5             | -3                 | PASS   |
| MOD-010 | 10            | 0                  | PASS   |
| MOD-015 | 15            | +2                 | PASS   |
| MOD-020 | 20            | +5                 | PASS   |

### 4. Hit Point Calculation
| Test ID | Constitution | XP     | Expected HP | Status |
|---------|--------------|--------|-------------|--------|
| HP-001  | 12           | 0      | 11          | PASS   |
| HP-002  | 16           | 301    | 18          | PASS   |
| HP-003  | 9            | 999    | 19          | PASS   |
| HP-004  | 20           | 299    | 15          | PASS   |

### 5. Alignment System
| Test ID | Axis 1 | Axis 2 | Expected Alignment | Status |
|---------|--------|--------|---------------------|--------|
| ALN-001 | 0      | 0      | Lawful Good         | PASS   |
| ALN-002 | 1      | 1      | True Neutral        | PASS   |
| ALN-003 | 2      | 0      | Chaotic Good        | PASS   |
| ALN-004 | 0      | 2      | Lawful Evil         | PASS   |

### 6. Save/Load System
| Test ID | Test Case           | Status | Verification Method       |
|---------|---------------------|--------|---------------------------|
| SAVE-01 | Character Save      | PASS   | File content verification |

### 7. Combat System
| Test ID | Damage | Healing | Expected HP | Status |
|---------|--------|---------|-------------|--------|
| DMG-001 | 2      | -       | 8           | PASS   |
| DMG-002 | 99     | -       | 0           | PASS   |
| HEAL-01 | 5      | 2       | 7           | PASS   |
| HEAL-02 | 5      | 99      | 10          | PASS   |

### 8. Experience System
| Test ID | Base XP | XP Gain | Expected XP | Expected Level | Status |
|---------|---------|---------|-------------|----------------|--------|
| XP-001  | 0       | 300     | 300         | 2              | PASS   |
| XP-002  | 300     | 600     | 900         | 3              | PASS   |

## 2. Web UI Tests - Selenium

### Test Suite Overview
| Test Category       | Test Count | Coverage Summary                  |
|---------------------|------------|-----------------------------------|
| Page Structure      | 3          | Tests core page elements          |
| Functionality       | 1          | Tests button interaction          |

### Detailed Test Cases

#### 2.1 Page Structure Tests
| Test ID | Test Case       | Element Locator       | Verifications | Status |
|---------|-----------------|-----------------------|---------------|--------|
| WEB-001 | Title Test      | Page Title            | Correct title text | PASS   |
| WEB-002 | Button Exists   | #Load button          | Exists, visible, enabled, correct text | PASS   |
| WEB-003 | Heading Exists  | h1#title              | Exists, visible, enabled, correct text | PASS   |

#### 2.2 Functionality Tests
| Test ID | Test Case       | Action Performed       | Expected Result | Status |
|---------|-----------------|------------------------|-----------------|--------|
| WEB-004 | Button Click    | Click #Load button     | Character cards appear | PASS   |
