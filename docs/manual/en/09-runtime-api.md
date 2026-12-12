# Runtime API

`ChiefVisualWaveManager.Instance` runs the playback. The namespaces are `VisualWaveUnityLib` (the Unity side) and `VisualWaveCoreLib` (script parsing).

| Call | What it does |
| --- | --- |
| `JumpPlayState((route, id), lineIndex, resetScreen)` | Draws from the given line of the given scene |
| `RenderVisualWaveScenarioLine()` | Advances to the next dialogue or choice |
| `BIsCommonStepaable()` | Whether a click may advance (`false` at a choice) |
| `LastRenderedScenarioID`, `LastRenderedScenarioLineIndex` | The current position (the values to save) |
| `ScreenControl` | Access to the handlers |

Line numbers count the scene's `SS#` line as 0.

## Start-up order

Prepare the save data before the first line is drawn. This is the order the starter's `StarterGameDriver` follows.

```csharp
SaveDataInterface.SetDefaultSceneID(("Prologue", 0));
SaveDataInterface.SetAdditionalMetaDataType(typeof(StarterSaveData));
SaveDataInterface.SetAdditionalDataType(typeof(StarterSaveData));
SaveDataInterface.TryLoadData(string.Empty);

ChiefVisualWaveManager.Instance.JumpPlayState(("Prologue", 0), 0);
```

Passing an empty string to `TryLoadData` starts with new data.

## Saving and loading

The library reads and writes the files; **your game code decides what to save and when**. The current position is not recorded automatically.

```csharp
SaveDataInterface.SetRawDataPath(Application.persistentDataPath + "/Save/");

// Save
var data = SaveDataInterface.GetSaveData();
var manager = ChiefVisualWaveManager.Instance;
data.SetSceneID(manager.LastRenderedScenarioID.Value);
data.SetLineIndex(manager.LastRenderedScenarioLineIndex);
SaveDataInterface.TrySaveAsFile();

// Load (the list starts with the newest)
string[] paths = SaveDataInterface.GetSaveDataPaths();
SaveDataInterface.TryLoadData(paths[0]);
manager.JumpPlayState(SaveDataInterface.GetSaveData().SceneID, 0, true);
```

Loading brings back global variables, visited scenes and additional data together.

> **Caution** Jumping to a line only runs the commands from that line on. Backgrounds and characters are set by earlier lines, so the simplest way is to restart at the beginning of the scene (line 0), as above. To resume at the exact sentence, save the state of the screen in the additional data too.

## Global variables

```csharp
var name = SystemResourceInterface.GetGlobalVariableDesc("MainCharacterName").Value;
SystemResourceInterface.SetGlobalVariableValue("Affinity", "3");
```

## Reading scripts

```csharp
ScenarioInterface.GetLine(sceneID, lineIndex, out string line);
ScenarioInterface.GetScenarioLineType(line);
ScenarioOptionReader.Has(line, "Typing");
```
