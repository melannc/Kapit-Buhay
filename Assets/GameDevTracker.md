# Kariton Warriors — Game Development Tracker
> Last Updated: May 2026
> Engine: Unity 6 (URP)
> Developer: Handuraw Studios

---

## 🗂️ Scene Sequence Overview
| Index | Scene Name | Type | Status |
|---|---|---|---|
| 0 | MainScene | Main Menu | 🔄 In Progress  |
| 1 | Day1PrologueCutscene | Cutscene | ⬜ Not Started |
| 2 | Day1PrologueFreeroam | Freeroam | 🔄 In Progress |
| 3 | Day1MorningCutscene | Cutscene | ⬜ Not Started |
| 4 | Day1MorningFreeroam | Freeroam | 🔄 In Progress |
| 5 | Day1AfternoonCutscene | Cutscene | ⬜ Not Started |
| 6 | Day1AfternoonFreeroam | Freeroam | 🔄 In Progress |
| 7 | Day1EveningCutscene | Cutscene | ⬜ Not Started |
| 8 | Day1EveningFreeroam | Freeroam | 🔄 In Progress |

---

## 🎮 Minigame Tracker

### 📍 Day1MorningFreeroam
> Phase: Morning | Accessible via cylinders in freeroam scene

| Minigame | Scene Name | Mechanic | Status | Notes |
|---|---|---|---|---|
| Eating Mechanic | ----- | ----- | ⬜ Not Started | Refer to Julia's work |
| Kariton Repair | ----- | ----- | ⬜ Not Started | Refer to Julia's work |

---

### 📍 Day1AfternoonFreeroam
> Phase: Afternoon | Accessible via cylinders in freeroam scene

| Minigame | Scene Name | Mechanic | Status | Notes |
|---|---|---|---|---|
| Sampaguita Selling | TBD | TBD | ⬜ Not Started | TODO: plan mechanic |
| Garbage Collection | Day1Garbage | Press keys in order quickly | 🔄 In Progress | TODO: Create signifier that player successfully gets trash, UI becoming green can work, improve UI |
| NPC Dialogue | TBD | TBD | 🔄 In Progress | TODO: Plan how to integrate long scripts of dialogue in game |

---

### 📍 Day1EveningFreeroam
> Phase: Evening | Accessible via cylinders in freeroam scene

| Minigame | Scene Name | Mechanic | Status | Notes |
|---|---|---|---|---|
| Scrap/Food Scavenging | Day1ScavengeScraps | Hide from tanod while getting scraps/food | 🔄 In Progress | TODO: Upload asset of tanod if available, and if envi is also ok, build around that. Make also UI for these tanod, like bar getting filled once you're in their sight |

---

### 📍 UI Elements
> Phase: VERY IMPORTANT, DO AS SOON AS DONE NA SILA SA UI DESIGN

| Name | Location | What it does | Status | Notes |
|---|---|---|---|---|
| Menu UI | MainScene | Design for Main menu | 🔄 In Progress | TODO: Replicated menu UI design from thesis paper |
| Pause Menu UI | General | Design for in game | ⬜ Not Started | TODO: Do ASAP |
| Toto Hunger Bar | General | Design for in game | ⬜ Not Started | TODO: Do ASAP |
| Kariton HP Bar | General | Design for in game | ⬜ Not Started | TODO: Do ASAP |


---

## 🧩 Core Systems
| System | Script | Status | Notes |
|---|---|---|---|
| Scene Management | GameManager.cs | ✅ Done | string[] sequence, GoToMinigame, ReturnFromMinigame |
| Player Movement | TotoMovementSc.cs | ✅ Done | Camera-relative, crouch, sprint |
| Camera | CameraController.cs | ✅ Done | Genshin-style, offset right, smooth zoom |
| Interaction System | IInteractable, PlayerTriggerDetector | ✅ Done | Interface-based, works for all interactables |
| Pause/UI | InGameUIManager.cs | 🔄 In Progress | Pause, settings, tutorial popup, hunger bar ---- TODO: UI |
| Hunger System | GameManager.cs | 🔄 In Progress | Variable exists, needs to decrease per minigame |
| Guard Patrol | GuardPatrol.cs + VisionConeDetector.cs | 🔄 In Progress | Patrol works, vision cone color WIP ---- TODO: Give player 2 lives, at 2nd fail, do small cutscene where MC is confronted by tanod |
| Hiding Mechanic | HidableInteractable.cs | ✅ Done | Teleport inside box, camera zoom out |
| Tutorial Popup | InGameUIManager.cs | 🔄 In Progress | Canvas exists, but not yet implemented ---- TODO: Find a way to implement this |
| Transition | MenuHandler.cs | 🔄 In Progress | TODO: Create animations and stuff |

---

## 🐛 Known Issues / TODO
- [ ] Vision cone material showing violet — needs URP transparent material
- [ ] Hunger bar not decreasing yet — need to hook into minigame completion
- [ ] Guard detection needs obstacle layer mask assigned
- [ ] Button sequence minigame needs win/lose condition connected to scene flow
- [ ] Garbage minigame needs score counter UI

---

## 💡 Future Ideas
- [ ] Add sound effects to key sequence minigame
- [ ] Add guard alert sound when player is spotted
- [ ] Add day/night lighting transition between phases
- [ ] Money earned from completing minigames
- [ ] Inventory system for collected scraps

---

## 📝 Developer Notes

### Interaction System
Uses IInteractable interface. Any new interactable just needs to implement:
- OnPlayerEnter() — show UI
- OnPlayerExit() — hide UI 
- Interact() — what happens on E press
DetectionBox (child of player) has Rigidbody (kinematic) + PlayerTriggerDetector

### Scene Flow
SceneBooter → boots GameManager → LoadNextScene() follows string[] sceneSequence
Minigames are accessed via GoToMinigame() and return via ReturnFromMinigame()
Index is preserved during minigame detours

### Hunger
Lives in GameManager.Instance.hunger
Decrease: GameManager.Instance.hunger -= 10f;
Clamp: Mathf.Clamp(GameManager.Instance.hunger, 0f, 100f);
UI reads it every frame in InGameUIManager.Update()

