# Spanish Inquisition

A first-person language learning game built in Unity. Fight enemies by translating words -- aim, shoot, and type the correct translation to defeat them.

Originally built in 24 hours as a Spanish learning tool, now refactored into a language-agnostic, data-driven architecture that supports any language pair.

## How It Works

1. Enemies spawn in waves and walk toward you
2. Click an enemy to lock on -- a word appears on screen
3. Type the correct translation to kill them
4. Wrong answers, skipping, or taking too long costs points or health
5. Survive all waves to win

## Features

- Any language pair via swappable Language Pack assets
- Data-driven difficulty profiles (time scale, scoring, wrong answer behavior)
- Data-driven level/wave definitions
- Per-difficulty high scores with encrypted save files
- Cross-platform save system (desktop file / WebGL PlayerPrefs)
- Gamepad support via Unity's new Input System + Gold Player controller
- 1000-word Spanish-English vocabulary included

## Architecture

The codebase follows composition over inheritance with ScriptableObject-based state management:

```
Scripts/
  Core/        -- POCOs and enums (WordPair, RunResult, DifficultyLevel, etc.)
  Data/        -- ScriptableObject definitions (DifficultyProfile, LanguagePack, EnemyDefinition, LevelDefinition)
  State/       -- Runtime state containers (GameSettings, ScoreState, SessionState)
  Words/       -- Word loading port/adapter (IWordProvider, FileWordProvider, ApiWordProvider, WordBank)
  Combat/      -- Combat state machine (CombatController, TranslationChecker, ChallengeResolver)
  Enemy/       -- Data-driven enemies (EnemyController, EnemySpawner, SpawnPoint)
  Player/      -- Player health + controller interface (IPlayerController, PlayerHealthController)
  Save/        -- JSON + AES save system (ISaveStorage, SaveManager, SaveEncryptor, SaveMigrator)
  Flow/        -- Scene management (GameFlowController, SceneNames)
  UI/          -- Focused UI components (MenuUI, PauseUI, GameHUD, EndScreenUI, BlurController)
```

Systems communicate through C# events on ScriptableObjects. The FPS controller is behind an `IPlayerController` interface, making it swappable.

## Adding a Language Pack

1. Create a JSON file in `Assets/StreamingAssets/words/` with the format:
   ```json
   [
     {"source": "hola", "target": "hello"},
     {"source": "gato", "target": "cat"}
   ]
   ```
2. Create a Language Pack asset (right-click > Create > Game > Language Pack)
3. Set the source/target language names and the JSON filename
4. Assign it to the GameSettings asset

## Requirements

- Unity 6 (6000.x)
- Universal Render Pipeline
- TextMeshPro
- Newtonsoft.Json (via Unity package)
- Gold Player (included)

## License

[MIT](LICENSE)
