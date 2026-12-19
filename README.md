# DGD721 Final Project - 3D Target Clicker

## About the Game
**3D Target Clicker** is a fast-paced 3D aim-trainer style clicking game built in Unity (C#). The player has 30 seconds to click spawning 3D targets before time runs out to achieve the highest score possible.

### Target Types & Mechanics
- **Normal Target (Green Cube):** 1 HP, rotates in place, gives **+10 points**.
- **Moving Target (Cyan Sphere):** 1 HP, moves horizontally in a sine wave, gives **+30 points**.
- **Armored Target (Red Cylinder):** 2 HP, bobs vertically and spins, turns **Yellow** after the first hit, gives **+80 points**.
- **Bonus Orb (Magenta Capsule):** Temporary spinning orb that adds **+3 seconds** to the timer when clicked.

---

## OOP Map (Checklist Breakdown)

| Checklist Item | OOP Concept | File(s) & Class Name(s) | How It Is Used |
| :--- | :--- | :--- | :--- |
| **1. Private Fields & Guarded Properties** | Encapsulation & Data Validation | `Assets/Scripts/PlayerStats.cs` (`PlayerStats`)<br>`Assets/Scripts/TargetBase.cs` (`TargetBase`)<br>*(All classes in `Assets/Scripts/`)* | Every field across all scripts is `private` (or `[SerializeField] private`). Guarded setters prevent invalid states: `PlayerStats.Score` cannot go below `0`, `PlayerStats.RemainingTime` is clamped between `0` and `maxTime`, `PlayerStats.PlayerName` falls back to `"Player"`, `TargetBase.CurrentHealth` is clamped between `0` and `maxHealth`, and `TargetBase.BasePoints` cannot be negative. |
| **2. Non-MonoBehaviour C# Class with Parameterized Constructor** | Plain C# Class & Constructor | `Assets/Scripts/PlayerStats.cs` (`PlayerStats`)<br>Used in `Assets/Scripts/GameManager.cs` (`GameManager`) | `PlayerStats` does not inherit from `MonoBehaviour`. It has the constructor `PlayerStats(string name, float startTime)` and is instantiated via `new PlayerStats(playerName, roundDuration)` inside `GameManager.StartGame()` to track player name, score, and remaining time. |
| **3. Base Class & At Least 3 Child Classes** | Inheritance | **Base:** `Assets/Scripts/TargetBase.cs` (`TargetBase`)<br>**Children:**<br>- `Assets/Scripts/NormalTarget.cs` (`NormalTarget`)<br>- `Assets/Scripts/MovingTarget.cs` (`MovingTarget`)<br>- `Assets/Scripts/ArmoredTarget.cs` (`ArmoredTarget`) | All three target types inherit shared health, color, initialization, and click-handling behavior from `TargetBase` while customizing their own stats, movement, and rewards. |
| **4. Virtual / Override Method Called via Base-Type List** | Runtime Polymorphism | `Assets/Scripts/TargetBase.cs` (`virtual MoveTarget`, `virtual OnClicked`)<br>`Assets/Scripts/MovingTarget.cs` (`override MoveTarget`)<br>`Assets/Scripts/ArmoredTarget.cs` (`override MoveTarget`, `override OnClicked`)<br>**Called in:** `Assets/Scripts/TargetSpawner.cs` (`TargetSpawner`) | `TargetSpawner` stores all active targets in `List<TargetBase> activeTargets` and loops through it in `UpdateSpawner()` calling `activeTargets[i].MoveTarget(deltaTime)`, executing each subclass's movement behavior polymorphically. |
| **5. Abstract Base Class, Abstract Method & Interface (2+ Classes)** | Abstraction & Interfaces | **Abstract Class & Methods:** `Assets/Scripts/TargetBase.cs` (`abstract class TargetBase`, `abstract SetupStats()`, `abstract GetScoreReward()`)<br>**Interface:** `Assets/Scripts/IClickable.cs` (`IClickable`)<br>**Implemented by:** `TargetBase` (`TargetBase.cs`) and `BonusOrb` (`BonusOrb.cs`)<br>**Used in:** `ClickInputHandler.cs` | `TargetBase` forces every child class to define its own stats and score formula. `IClickable` provides a shared `OnClicked()` contract used by both targets (`TargetBase`) and time pickups (`BonusOrb`), allowing `ClickInputHandler` to interact with any clickable object via `GetComponent<IClickable>()`. |
| **6. At Least 6 Classes with Single Responsibilities** | Modularity / Separation of Concerns | 9 classes + 1 interface in `Assets/Scripts/`: `IClickable`, `PlayerStats`, `TargetBase`, `NormalTarget`, `MovingTarget`, `ArmoredTarget`, `BonusOrb`, `TargetSpawner`, `ClickInputHandler`, `GameManager` | Responsibilities are split cleanly: `PlayerStats` manages data, `TargetSpawner` handles spawning and updating objects, `ClickInputHandler` handles mouse/keyboard input and raycasting, `GameManager` manages game loop/UI, and each target/orb handles its own behavior. |

---

## How to Run
1. Open the project in Unity (`6000.3.4f1` or compatible Unity 6 version).
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press **Play**, click the targets with the left mouse button, and press **R** (or click the button) on Game Over to restart.