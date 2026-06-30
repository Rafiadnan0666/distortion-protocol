# Distortion Protocol

A 2D top-down turn-based tactical RPG built in Unity (URP 2D). Explore a procedurally generated corrupted zone, engage in JRPG-style turn battles with a progressive shield/block system, destroy the Distortion Core, and escape.

---

## How to Run

1. Open the project root in **Unity 2022.3+** (URP 2D template).
2. Open **Scenes/MainMenu.unity** (or **Scenes/main.unity**).
3. Press **Play**.
4. From MainMenu: press **Enter/Space** to start, **Escape** to quit.

### Build Settings
Both scenes are already registered in `ProjectSettings/EditorBuildSettings.asset`:
- **Assets/Scenes/MainMenu.unity** — Main menu (index 0)
- **Assets/Scenes/main.unity** — Game world (index 1)

If you use a **development build** (non-Editor), go to **File → Build Settings** and verify both scenes are listed. The MainMenu scene must be at index 0 and main at index 1 for menu navigation to work.

### First Launch
On first play, create a `PrefabLibrary` asset:
1. In the Unity Editor, right-click anywhere in the Project window.
2. Select **Create → DistortionProtocol → PrefabLibrary**.
3. The asset appears in your selected folder. No further configuration is needed — factory methods have inline defaults.
4. Drag the asset onto the `prefabLibrary` field of the `GameBootstrapper` component (on the Main Camera) to use its factory methods for player, NPC, physician, and DistortionCore creation.

---

## Game Flow

```
MainMenu (MenuManager)
  │  Press Start
  ▼
GameBootstrapper.Awake()
  │  Creates all persistent managers
  │  Spawns player, camera, world, NPCs, physician
  ▼
Exploration (WorldGenerator, tile chunks)
  │  WASD move, Space interact
  │  Talk to NPCs → dialogue
  │  Visit physician → heal
  │  Find DistortionCore → destroy it
  │  Stay inside boundary (timer warns, then game over)
  │  Encounter enemy → trigger battle
  ▼
Battle (BattleManager, turn-based)
  │  Player turn: Attack / Defend / Skill
  │  Enemy turn: AI decides action
  │  Shield progression: Active→Cracked→Fractured→Broken→Stun
  │  Turn timer (12s) auto-attacks on expire
  ▼
Win → Explore further / Destroy Core → Outro → Victory → MainMenu
Lose → Game Over → Retry / MainMenu / Quit
```

---

## Controls

| Key | Context | Action |
|-----|---------|--------|
| W/A/S/D | Exploration | Move player (first press also starts the mission timer) |
| Space | Exploration | Interact (NPC, core) |
| Escape | Anywhere | Pause / Resume |
| Escape | Game Over | Main Menu |
| Enter/Space | Game Over | Retry |
| R / F5 | Paused (exploration) | Restart game |
| M | Paused (exploration) | Main Menu |
| Q | Game Over | Quit game |
| 1-4 | Battle (player turn) | Use skill |
| Mouse click | Battle | Attack / Defend / Skill buttons |

---

## Architecture (Where → Where → Why)

### Entry Point
`GameBootstrapper` (in `main.unity` as a component on Main Camera) runs `Awake()` and detects the active scene.  
- If **MainMenu**, it creates `MenuManager` and returns.  
- Otherwise, it instantiates every manager singleton and world object procedurally.

Each manager follows a **lazy singleton** pattern:
```csharp
public static ClassName Instance { get; private set; }
void Awake() {
    if (Instance != null && Instance != this) { Destroy(gameObject); return; }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```
**Why:** No scene dependency. Every manager is created at runtime from code, so the game works without any prefabs or inspector setup (except `GameBootstrapper`'s public references).

### PrefabLibrary (ScriptableObject Factory)
`PrefabLibrary` is a `ScriptableObject` with factory methods `CreatePlayer()`, `CreatePhysician()`, `CreateNPC()`, and `CreateDistortionCore()`. These methods create game objects with all required default components attached. `GameBootstrapper` checks for a `PrefabLibrary` reference first; if null, it falls back to inline construction.

**Why:** Satisfies the ScriptableObject + Prefab implementation requirement without needing actual `.prefab` asset files. The factory pattern lets us create complex objects in one call while keeping defaults in a single place.

### Event Bus (Loose Coupling)
`EventBus` is a static class with 38 events. Managers subscribe in `Awake()` and unsubscribe in `OnDestroy()`:
```csharp
EventBus.OnGameStateChanged += HandleGameState;   // subscribe
EventBus.OnGameStateChanged -= HandleGameState;   // unsubscribe
```
**Why:** Decouples systems entirely. `BattleManager` doesn't need a reference to `UIManager`. It just raises `EventBus.RaisePlayerDamaged(...)` and the UI layer picks it up.

### State Machine
`GameManager` tracks `GameState` (Exploration, Dialogue, Cutscene, Battle, Paused, GameOver).  
`BattleManager` tracks `BattleState` (Idle, Start, PlayerTurn, EnemyTurn, Win, Lose).  

`GameManager.SetState()`:
1. Guards against redundant state changes.
2. Raises `EventBus.RaiseGameStateChanged()`.
3. Sets `Time.timeScale = 0` on pause, `= 1` on resume.

**Why:** Centralized state prevents conflicting inputs. UI toggles based on state, not direct calls.

### Shield / Block System
`BattleUnit.ShieldState` progresses: **None → Active → Cracked → TwiceBlocked → Broken (+Stun)**.  
Each state reduces damage by a different multiplier (75/50/30/0%). The shield breaks on the 4th consecutive block, stunning the unit.

`DamageCalculator.IsShieldBreakHit(ShieldState)` returns true with increasing probability as the shield degrades (5%/15%/40%/0%).  

**Why:** Creates strategic tension. Blocking multiple times in a row is risky — the shield can break early and leave you vulnerable.

### Defense Break
`SkillSystem` applies a temporary defense reduction via `BattleUnit.ApplyDefenseBreak(amount, duration)`.  
- Glitch Beam: 30% chance to reduce defense by 2 for 3s.  
- Reality Collapse (Ultimate): guaranteed 5 defense reduction for 4s.

`EnemyAI` reacts to the player's shield state — attacks aggressively when shield is cracked/broken, defends when shield is active.

**Why:** Adds a debuff layer that rewards strategic skill usage and makes enemy behavior feel adaptive.

### World Generation
`WorldGenerator` streams **chunks** (10×10 tiles) around the player using FBM noise for biome blending (grass → stone → corrupted → deep). Enemies, props, and the Distortion Core are spawned per-chunk.

`TileGenerator` uses octave-based Perlin noise, corruption threshold, and biome blending to create varied terrain. Edge tiles mark biome boundaries.

**Why:** Infinite-feeling map without loading screens. Per-chunk spawning keeps memory bounded.

### Audio
`SFXGenerator` procedurally creates all 15 `AudioClip`s (attack, hit, explosion, heal, shield sounds, victory fanfare, etc.) using sine waves, noise, envelopes, and glitch algorithms.  

`AudioManager` caches clips in a `Dictionary<AudioType, AudioClip>`. In the editor, it tries to load from `SoundLibrary` first; in builds, generated clips are the sole source (ScriptableObject fields can't be modified at runtime).

`SFXGenerator.GenerateAllClips()` is **not editor-only** — the `#if UNITY_EDITOR` guard was removed so generated clips work in development builds and standalone players. `AudioManager.CacheClips` calls it unconditionally as a fallback when `soundLibrary` fields are null.

**Why:** Zero external audio assets required. The game has full sound out of the box, even in built executables.

### Dialogue System
`DialogueUI` renders text with a typewriter effect, color-coded speaker labels, and emotion indicators derived from content (`[EXCITED]`, `[CURIOUS]`, `[WARNING]`, `[PENSIVE]`, `[CONFIRM]`).  

`DialogueData` is a `ScriptableObject` with a list of `DialogueLine` structs (speaker, text, optional choices).  

**Why:** No third-party dialogue plugin needed. Custom system is tightly integrated with the event bus and state machine.

---

## ScriptableObjects (Assign in GameBootstrapper Inspector)

| Asset | Required? | Purpose |
|-------|-----------|---------|
| `SoundLibrary` | Yes | 15 AudioClip references (auto-generated at runtime if null) |
| `EnemyData[]` | Yes | Enemy stats, skills, sprites, invisibility settings |
| `CoreData` | Yes | Core HP, boss config |
| `SkillData[]` | Optional | Player skills (fallback: Slash + Glitch Beam + Reality Collapse) |
| `DialogueData[]` | Optional | NPC dialogue lines (NPCs skipped if null) |
| `Sprite` references | Optional | Player, core, boss, prop sprites (fallback: procedural diamond sprites) |

If no `SkillData` is assigned, the player gets 3 default skills created at runtime:
- **Slash** (Attack, 25 damage, blue)
- **Glitch Beam** (Skill, 35 damage, magenta, 30% defense break chance)
- **Reality Collapse** (Ultimate, 60 damage, red, guaranteed defense break)

---

## Key Constants & Tuning

| Parameter | Location | Default | Notes |
|-----------|----------|---------|-------|
| Turn time limit | `BattleManager.turnTimeLimit` | 12s | Auto-attacks on expiry |
| Mission timer | `MissionTimer.totalTime` | 120s | Staged warnings at 15s/5s |
| Zone boundary | `BoundarySystem.warningRadius/deathRadius` | 70/90 units | Countdown before game over |
| Heal amount | `PhysicianNPC.healAmount` | 30 HP | 10s cooldown |
| World radius | `WorldGenerator.worldRadius` | 80 units | Chunk streaming within view |
| Tile chunk size | `TileGenerator.chunkSize` (via WorldGenerator) | 10 | LOD-style tile streaming |
| Crit chance | `DamageCalculator` | 12% | 2.2x multiplier |
| Damage variance | `DamageCalculator` | ±15% | Uniform random |
| Shield damage reduction | `BattleUnit` | 75/50/30/0% | Active/Cracked/Fractured/Broken |

---

## Extending

### Add a new skill
1. Create a `SkillData` ScriptableObject (right-click in Project → Create → SkillData).
2. Set `skillType`, `damage`, `effectColor`, etc.
3. Assign it to `playerSkills[]` in `GameBootstrapper`.
4. The `SkillSystem` routes by `skillName`: add a new `case` in the switch to define unique behavior.

### Add a new enemy type
1. Create an `EnemyData` ScriptableObject.
2. Assign HP, damage, defense, skills, and optional `isInvisible`.
3. Add it to `enemyTypes[]` in `GameBootstrapper`.

### Add a new NPC
1. Create a `DialogueData` ScriptableObject with dialogue lines.
2. Add it to `npcDialogues[]` in `GameBootstrapper`.
3. `GameBootstrapper.SpawnNPCs()` picks random dialogues from this list.

### Add a new event
1. Add the event delegate and `Raise` method in `EventBus.cs`.
2. Subscribe in the appropriate manager's `Awake()`.
3. Raise from anywhere: `EventBus.RaiseYourEvent(...)`.

---

## Known Limitations

- **No save/load system.** Score and high score persist via `PlayerPrefs`, but game state does not.
- **No inventory or items.** Combat is skill-only (no potions, no equipment).
- **Single player unit.** No party system.
- **Procedural sprites** are simple diamond/gradient textures. Use real sprites by assigning them in the `GameBootstrapper` inspector for better visuals.
- **Audio clip generation** happens at startup and generates all 15 clips every run (no caching to disk). Acceptable for a mini-game.
- **MainMenu scene** is minimal (just a background and Start/Continue/Quit buttons). The `GameBootstrapper` on the Main Camera spawns the `MenuManager` dynamically.
- **Font rendering** uses `UIFontHelper.GetFont()` which tries 6 font names (`LegacyRuntime.ttf`, `Arial.ttf`, `Arial`, `LiberationSans SDF`, `Consola`, `Courier New`) before falling back to a throwaway `TextMesh`. If none are available, text will use the default Unity fallback font.

---

## File Structure (Assets/Script/)

```
Script/
├── GameBootstrapper.cs           # Entry point, creates everything (uses PrefabLibrary)
├── Core/
│   ├── GameState.cs              # GameState / BattleState enums
│   ├── GameManager.cs            # Singleton state/score manager
│   └── EventBus.cs               # 38-event static event bus
├── Data/
│   ├── PrefabLibrary.cs          # ScriptableObject: factory methods (Player, NPC, Physician, Core)
│   ├── SkillData.cs              # ScriptableObject: skill definitions
│   ├── EnemyData.cs              # ScriptableObject: enemy definitions
│   ├── DialogueData.cs           # ScriptableObject: dialogue trees
│   ├── CoreData.cs               # ScriptableObject: core config
│   └── CharacterData.cs          # ScriptableObject: character stats
├── Battle/
│   ├── BattleManager.cs          # Orchestrator, turn timer, state
│   ├── BattleTransition.cs       # Screen transitions for battle entry/exit
│   ├── BattleUnit.cs             # Combatant: HP, shield, stun, defense break
│   ├── DamageCalculator.cs       # Damage formulas, crit, shield break chance
│   ├── TurnManager.cs            # Turn sequencing
│   ├── SkillSystem.cs            # Skill execution + ultimate routing
│   └── EnemyAI.cs                # Decision-making (attack/defend/skill)
├── World/
│   ├── WorldGenerator.cs         # Chunk-streaming world controller
│   ├── TileGenerator.cs          # FBM noise tilemap generation
│   ├── EnemySpawner.cs           # Chunk-based enemy population
│   ├── EnemyWorldController.cs   # Patrol/chase AI on world map
│   ├── CoreSpawner.cs            # DistortionCore placement
│   ├── DistortionCore.cs         # Main objective: interact to destroy
│   ├── BossTrigger.cs            # Boss encounter trigger zone
│   ├── PropsSpawner.cs           # Environment props (stones, pillars, etc.)
│   ├── PlayerController.cs       # WASD movement + rotation
│   ├── SpriteAnimator.cs         # Sprite frame animation
│   ├── InputHandler.cs           # Input abstraction layer
│   ├── InteractionSystem.cs      # Proximity interaction (Space key)
│   ├── NPCController.cs          # Dialogue NPC with patrol + proximity hint
│   ├── PhysicianNPC.cs           # Healing NPC with range indicator + VFX
│   ├── MissionTimer.cs           # 120s countdown with staged warnings
│   ├── BoundarySystem.cs         # Zone enforcement (warning → death)
│   ├── WaypointSystem.cs         # Screen-edge arrow pointing to target
│   └── InvisibleEnemyController.cs # Stealth enemy reveal + fade
├── UI/
│   ├── UIManager.cs              # Builds/manages all UI procedurally
│   ├── HealthBar.cs              # Fill bar with dynamic border + HP text
│   ├── FloatingDamageText.cs     # Object-pooled damage number popups
│   ├── ObjectiveUI.cs            # Top-of-screen mission text
│   ├── MissionLogUI.cs           # Full-screen mission log overlay
│   ├── WarningUI.cs              # Zone boundary warning overlay
├── Dialogue/
│   ├── DialogueManager.cs        # Dialogue flow controller
│   ├── DialogueUI.cs             # Typewriter text, choices, emotions
│   └── CutsceneManager.cs        # Intro/outro/battle cutscenes
├── Audio/
│   ├── SoundLibrary.cs           # ScriptableObject: AudioClip container
│   ├── SFXGenerator.cs           # Runtime procedural audio clip generation
│   └── AudioManager.cs           # Singleton SFX/music player
├── Menu/
│   └── MenuManager.cs            # Procedural MainMenu (Start/Continue/Quit)
└── Utilities/
    ├── CameraController.cs       # Follow/look-at camera
    ├── CameraShake.cs            # Screen shake with patterns
    ├── FadeController.cs         # Screen fade/flash (unscaled time)
    ├── EffectsManager.cs         # Particles, shockwaves, beams, screen flash
    ├── GameColors.cs             # 22 named color constants
    ├── UIFontHelper.cs           # Multi-font fallback (LegacyRuntime → Arial → fallback chain)
    ├── HitFlash.cs               # Damage flash on SpriteRenderer
    └── ProceduralCreatureBuilder.cs # Runtime sprite/material generation
```
