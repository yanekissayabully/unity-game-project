# REWIND HEIST

> *One thief. One vault. Every time you rewind, your past self keeps working for you.*

A solo 2D pixel-art puzzle-platformer for PC, made in Unity for the **Unity Game Engine 1 (Fall 2026)** course project.

| | |
|---|---|
| **Genre** | 2D puzzle-platformer, time-loop heist |
| **Platform** | PC (Windows build) |
| **Engine** | Unity 6000.6.1f1, Universal 2D |
| **Team** | Solo project |
| **Content** | 23 levels in 4 worlds, 13 mechanics (plates, levers, pulse buttons, lasers, blinking lasers, smart guards, security cameras, jump pads, spikes, portals, phase platforms, crumbling blocks, rising acid), a shop with a dash gadget and skins, hidden memory shards, 1 unlockable gadget, 3-star ranking |

---

## 1. Concept pitch

**One sentence:** You are a thief who can rewind time by 30 seconds at most, but your previous run does not disappear, it becomes a clone that repeats your exact moves, so you cooperate with yourself to crack the vault.

**Hook.** A heist usually needs a crew: one person on the switch, one holding the door, one stealing the loot. In Rewind Heist *you are the whole crew*. You play a run, press rewind, and your first run becomes a "ghost" that does exactly what you did. Then you play again alongside it, and then again with two ghosts.

**Example puzzle.** The vault door only stays open while a pressure plate is held down, and the plate is far from the door. Run 1: stand on the plate. Rewind. Run 2: your clone holds the plate, you walk through the open door, grab the gem and leave.

**Why it works solo:** one core idea (record inputs, replay them as clones). Every level is a new combination of the same few parts: plates, doors, lasers, guards, gems.

---

## 2. Core gameplay loop

```
Start a loop (clones from earlier loops replay from the start)
      │
      ▼
Play your run: move, jump, stand on plates, grab the gem
      │
      ├── Touched a laser / caught by a guard ──► the run restarts (clones stay)
      ├── Press R or time runs out ──► the run becomes a clone, a new loop begins
      └── Gem taken and exit reached ──► level complete, 1-3 stars
```

---

## 3. Mechanics

### 3.1 Controls
| Action | Keys |
|---|---|
| Move | `A` / `D` or `←` / `→` |
| Jump (hold for a higher jump) | `Space` |
| Double jump (after the gadget is unlocked) | `Space` again in the air |
| **Rewind: save this run as a clone and start a new loop** | `R` |
| Restart the whole level (delete all clones) | `T` |
| Pause menu | `Esc` |

### 3.2 The rewind system
- The game records the player's **inputs on every physics step** (move direction, jump pressed, jump held).
- When the player presses `R` (or the 30 second loop timer ends), the recording is given to a new **clone**. Everyone returns to the start and the loop begins again.
- A clone replays the recorded inputs through the same movement script as the player, so it jumps and walks the same way. When its recording ends it keeps standing still, so it can hold a plate.
- Clones can press plates and collect the gem. Lasers and guards ignore clones, they only catch the live player.
- At most 2 clones exist at the same time.

### 3.3 Level objects
| Object | Behaviour |
|---|---|
| **Pressure plate** | Active only while the player or a clone stands on it. |
| **Door** | Opens while its plate is active. Some doors need several plates at once. |
| **Laser** | Deadly beam. Switched off while its plate is pressed. Touching it restarts the run. |
| **Guard** | Patrols back and forth. Catching the live player restarts the run. Resets with every loop, so clones can rely on it. |
| **Gem** | Must be collected by the player or any clone in the current loop. It comes back on every new loop. |
| **Exit** | Works only for the live player and only when all gems are collected. |

### 3.4 Win / lose
- **Win:** all gems collected (by anyone) and the live player reaches the exit.
- **Run fails:** laser or guard touches the player. The run restarts, clones stay.

---

## 4. Progression and saved data

| # | Name | New element |
|---|---|---|
| 1 | First Loop | Plate + door, first clone |
| 2 | Two Keys | One door that needs two plates, plate on a ledge |
| 3 | High Ledge | Clones climb platforms |
| 4 | Laser Hall | Lasers switched off by plates; beating it unlocks the **Double Jump** gadget |
| 5 | Guard Duty | Guard patrol: a clone fetches the gem, the player takes the bridge |
| 6 | The Vault | Everything together, double jump required |

- Each level unlocks the next one.
- **Stars (1–3):** 1 for finishing, 2 for finishing within 1.5x the par time, 3 for finishing within the par time using at most the par number of clones.
- **Gadget:** beating level 4 ("Laser Hall") unlocks the double jump for all later runs (clones use it too).

**Saved between sessions** (JSON in `PlayerPrefs`, see `SaveSystem.cs`): unlocked levels, stars and best time per level, the gadget, and all settings.

---

## 5. UI, menus and settings

- **Main menu:** animated title screen (the hero runs, his ghost clone follows), Play / Continue, Level select (23 cards with stars, best time, shard marks and locked levels), Settings, Quit.
- **HUD:** clones used / available, loop timer, level name, controls hint.
- **Pause menu (`Esc`):** Resume, Restart level, Settings, Main menu.
- **Result screen:** stars, time, best time, clones used, next level / restart / menu.
- **Settings (all saved):** master / music / effects volume, fullscreen, window size, screen shake, reset progress.

The canvas uses `Canvas Scaler → Scale With Screen Size` and centered anchors, so the UI adapts to different resolutions and aspect ratios.

---

## 6. Visual and audio style

- **Style:** pixel art with a limited palette. Dark purple walls, cyan thief, violet semi-transparent clones, red guard and lasers, gold gem, green exit. Sprites are imported with Point filter and 16 pixels per unit, tiles are painted on a Tilemap with a Composite Collider.
- **Audio:** the chiptune music loop and all sound effects (jump, plate, gem, rewind, fail, win, click) are **generated from code** at start (`AudioManager.cs`), so there are no audio files and no licensing issues.
- **Feedback:** screen shake when caught (can be turned off), laser pulse, stars on the result screen.

---

## 7. Technical overview

**Controls:** Unity Input Manager (`Horizontal`, `Jump` axes) plus `R`, `T` and `Esc` keys.

| Script | Responsibility |
|---|---|
| `InputFrame` | One physics step of input (move, jump pressed, jump held) |
| `PlayerInputReader` | Reads the keyboard and produces an `InputFrame` |
| `PlayerMotor` | Movement, jump, double jump with a `Rigidbody2D`. Shared by the player and the clones |
| `LivePlayer` | Reads input, moves the motor and records every `InputFrame` |
| `CloneReplayer` | Replays a recorded list of `InputFrame` through its own motor |
| `TimeLoopManager` | Starts loops, spawns clones, handles rewind / restart / failed run, loop timer |
| `PressurePlate`, `Door`, `Gem`, `ExitGate` | Level logic, resets with each loop |
| `Laser`, `Guard` | Hazards that restart the run of the live player |
| `LevelFlow` | Level title, par time, stars, saving the result, result screen |
| `MainMenu`, `PauseMenu`, `SettingsPanel`, `UiFactory` | Menus built from code on a scaling canvas |
| `SaveSystem`, `GameSettings`, `LevelCatalog`, `GameEvents` | Saved data, settings, level names, small event hub |
| `AudioManager`, `CameraShake` | Generated sound and music, screen shake |
| `DevAutoplay` (editor only) | Test bot that plays the intended solution of every level |
| `RewindHeistBuilder` (Editor) | Builds the 23 levels and the menu from ASCII maps, sets the build settings, makes the Windows build |

### Folder structure
```
Assets/_Project/
  Art/        Sprites, Tiles, Palettes
  Editor/     RewindHeistBuilder (level generator and build menu)
  Prefabs/    Clone
  Scenes/     MainMenu, Level_01 ... Level_06, Template/LevelTemplate
  Scripts/    Core, Player, TimeLoop, LevelObjects, UI, Audio, CameraFx
```

### Code style
C# with `RewindHeist` namespace, one class per file, `_camelCase` private fields, `[SerializeField]` instead of public fields, small single-purpose scripts.

### Building the levels
`Rewind Heist → Build Levels And Menu` in the Unity menu regenerates all scenes from the ASCII maps in `RewindHeistBuilder.cs` (legend: `#` wall, `=` platform, `S` start, `a-c` plates, `A-C` doors, `1-3` plate lasers, `~` `^` blinking lasers, `P` jump pad, `G` gem, `g` guard, `E` exit). `Rewind Heist → Build Windows Player` makes the `.exe` in `Builds/RewindHeist/`.

---

## 8. Course criteria mapping

| Criterion | Where it is covered |
|---|---|
| Source control | Git repository on GitHub, regular commits |
| Concept pitch | Section 1 and the pitch presentation |
| Inputs | Keyboard: move, jump, rewind, restart, pause, double jump |
| Mechanics | Input recording and replay, clones, plates, doors, lasers, guard, double jump, stars |
| Progress | Unlockable levels, stars, best times, gadget, saved between sessions |
| Visuals | Pixel art, tilemap levels, animated characters, laser pulse, screen shake |
| UI | Main menu, level select, HUD, pause menu, result screen, scaling canvas |
| Settings | Volumes, fullscreen, window size, screen shake, saved between sessions |
| Content | 23 levels, 13 mechanics (smart guards, security cameras, levers, pulse buttons, crumbling blocks, rising acid, lasers, blinking lasers, guards, jump pads, spikes, portals, phase platforms), memory shards, multi-plate doors, up to 3 clones, 1 unlockable gadget |
| Build | Windows (PC) build |
| Project structure | `Assets/_Project/...` folders above |
| Code style | Conventions above |

---

## 9. How to play and test

**Walkthrough** (every level: collect the gem, reach the green exit):

| # | Solution |
|---|---|
| 1 | Walk to the plate, press `R`. The clone holds the plate, the door opens, walk to the gem and the exit. |
| 2 | Run 1: stand on the plate on the floor, `R`. Run 2: jump onto the small ledge and stand on its plate, `R`. Run 3: walk under the ledge, through the door to the exit. |
| 3 | Run 1: jump onto the ledge, stand on its plate, `R`. Run 2: go through the door, jump onto the second ledge for the gem, then to the exit. |
| 4 | Run 1: stand on the first plate, `R`. Run 2: walk through the first laser (switched off) and stand on the second plate, `R`. Run 3: walk through both lasers, take the gem, exit. |
| 5 | Run 1: stand on the plate at the start, `R`. Run 2: walk to the gem (the guard cannot hurt clones), wait, `R`. Run 3: jump up the two platforms (bridge) above the guard, walk to the door and the exit. |
| 6 | Needs the double jump. Run 1: double jump (`Space` twice) onto the high ledge and stand on its plate, `R`. Run 2: stand on the floor plate, `R`. Run 3: go through the door and the switched-off laser, take the gem, wait until the guard walks to the left and jump over it to the exit. |

**Testing tips**
- Open the Windows build (`Builds/RewindHeist/RewindHeist.exe`) or press Play in the `MainMenu` scene.
- In the main menu press **F9** to unlock all levels and the double jump gadget.
- Close and start the game again to check that progress, stars and settings are saved.
- Resize the window or change its size in Settings to check that the UI adapts.
- `Rewind Heist → Run Autoplay Test` in the Unity menu starts a bot that plays the intended solution of all 23 levels (and checks the hidden shards); `autoplay_from.txt` with a level number starts it at that level and writes `PASSED` / `FAILED` lines to `build_log.txt` (editor-only, it is not part of the build).

---

## 10. Credits

Solo project. Art, code and audio were made for this course project. Sprites were generated procedurally, all sounds are generated at runtime.

## 11. Levels added in the second pass

| # | Name | New idea |
|---|---|---|
| 7 | BLINK | Lasers that switch on and off by themselves. Wait in the gap, run, let a clone hold the far plate. |
| 8 | BOUNCE | Orange jump pads throw you high. Two doors, two plates on high ledges. |
| 9 | THREE'S A CROWD | Three plates, three clones, then jump over the guard. |
| 10 | GRAND HEIST | Everything together: pad, blinking lasers, three plates, three clones. |

Each level also has its own colour tint. Walkthrough hints are shown in the level (bottom of the screen). The autoplay bot passes all 10 levels.

## 12. World 2 and a harder, more rewarding game

Loops are now shorter (20-40 s) and the star pars are stricter, so a run has to be planned, not just walked.

| # | Level | New idea |
|---|-------|----------|
| 11 | TWO WORLDS | **Portals:** a wall splits the room; step into the blue portal, come out of the orange one. The clone holds the plate. |
| 12 | SPIKE RUN | **Spikes** reset the loop. Hop over them and grab the optional shard. |
| 13 | THIN AIR | **Phase platforms** appear and vanish on a rhythm (they flicker before they go). Two clones, a hidden shard over the middle block. |
| 14 | ECHO CHAMBER | Portals plus two plates plus a shard: the clone must be in the right place at the right moment. |

New scripts: `Spikes.cs`, `Portal.cs` (keeps velocity, 0.4 s cooldown), `PhasePlatform.cs` (driven by `TimeLoopManager.LoopElapsed`, so a clone sees the same rhythm as the player), `Shard.cs`.

**Memory shards:** one optional collectible per world-2 level (levels 12-14). It is saved in `SaveSystem`, shown on the level card and on the result screen, and counted in the menu (SHARDS n / m).

## 13. World 3: time puzzles

World 3 adds mechanics that only make sense with a time loop: what your past self does can help you or ruin your run.

| # | Level | New idea |
|---|-------|----------|
| 15 | FLIP SWITCH | **Lever:** flips on/off every time anyone steps on it, clones included. Two passes cancel out, so you have to jump over it. |
| 16 | BRIDGE OF TIME | **Crumbling blocks:** break shortly after anyone walks on them and stay broken for the rest of the loop. If your clone uses the bridge, it is gone for you: one of you must take the long way. |
| 17 | ACID LIFT | **Rising acid:** starts rising a few seconds into every loop. It melts the live player but not clones, so a clone can hold a plate inside it. |
| 18 | PULSE | **Pulse button:** opens its door for 2 seconds only, standing on it does not keep it open. You cannot wait on the vanishing blocks, so the clone has to press it late, at the right moment. |
| 19 | MELTDOWN | Lever + plate + laser + acid: one clone flips the lever and holds the plate, you must not touch the lever again. |
| 20 | TIME BREAKER | Finale: two clones, a portal, a laser and a pulse door, with the acid as a time limit. |

New scripts: `CrumbleBlock.cs`, `RisingAcid.cs`. `PressurePlate.cs` got a `PlateMode` (Hold / Lever / Pulse); levers and pulse buttons reset on `TimeLoopManager.LoopReset`, so every loop is the same for the player and the clones. In the level builder a level sets them with `PlateModes = "a:L,b:P2"` and `AcidDelay` / `AcidSpeed`; `k` in a map is a crumbling block.

## 14. World 4: security, and the shop

**Smart guards** (`Guard.cs`, a small state machine: Patrol, Alert, Chase, Search, Return):
- a vision cone in front of them (drawn in the level); walls block their view, they cannot see you on a higher ledge;
- "!" when they spot someone, then they chase; when they lose the target they walk to where they last saw it, look around ("?") and go back to the patrol;
- they never walk off ledges or through walls and stay inside a leash area;
- they chase **clones** too, so a clone is a decoy that keeps a guard busy (only the live player gets caught).

**Security cameras** (`SecurityCamera.cs`): hang from the ceiling and sweep left and right (driven by the loop timer). If the beam stays on the live player for 0.2 s, the alarm resets the run. Walls and clones block the beam, so you can hide in shadows or behind your past self.

| # | Level | Idea |
|---|-------|------|
| 21 | EYES UP | Camera sweep. Wait in the shadow, run to the cover in the middle, wait again, then run for the door. |
| 22 | DECOY | A fast guard in a low tunnel. Let him chase you into the pit; next loop your clone is the bait while you hide on a ledge and sneak behind him. |
| 23 | NIGHT SHIFT | Camera first, then a guard to jump over. |

**Shop** (`ShopCatalog.cs`, main menu → SHOP): coins are earned with stars (10) and memory shards (25), see `SaveSystem.Coins`.
- **Rocket Dash** gadget: SHIFT dashes forward, once per jump. It is a normal input (`InputFrame.Dash`), so clones replay it.
- **Skins**: the suit of the player sprite is recoloured at runtime (`SkinRecolor.cs`).
- **Clone trails**: the colour of the clone afterimage.
Purchases are saved with the progress.

## 15. Game feel and polish

- **Particles** (`Fx.cs`): bursts when a gem is taken, a plate is pressed, a pad launches, a clone is born, the player is caught or the level is won (confetti).
- **Clone trail:** clones leave a fading purple afterimage while they move.
- **Dust:** puffs when running, jumping and landing (`SpriteAnimator`).
- **Atmosphere** (`LevelAmbience.cs`): two-layer skyline, floating dust and soft 2D lights on gems, plates, lasers, pads and the exit. The glow of a plate turns green while it is pressed.
- **Transitions** (`ScreenFader.cs`): every scene change fades through black. Each level opens with a big title card, the result screen pops in.
