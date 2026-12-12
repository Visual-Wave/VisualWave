# 运行时 API

剧情推进由 `ChiefVisualWaveManager.Instance` 负责。命名空间是 `VisualWaveUnityLib`（Unity 侧）和 `VisualWaveCoreLib`（剧本解析）。

| 调用 | 作用 |
| --- | --- |
| `JumpPlayState((route, id), lineIndex, resetScreen)` | 从指定场景的指定行开始绘制 |
| `RenderVisualWaveScenarioLine()` | 推进到下一句台词或选项 |
| `BIsCommonStepaable()` | 能否点击跳到下一步（选项处为 `false`） |
| `LastRenderedScenarioID`, `LastRenderedScenarioLineIndex` | 当前位置（需要保存的值） |
| `ScreenControl` | 访问处理器 |

行号把该场景的 `SS#` 行记为 0。

## 启动顺序

在绘制第一句台词之前要先准备好存档数据。起始项目的 `StarterGameDriver` 按以下顺序执行。

```csharp
SaveDataInterface.SetDefaultSceneID(("Prologue", 0));
SaveDataInterface.SetAdditionalMetaDataType(typeof(StarterSaveData));
SaveDataInterface.SetAdditionalDataType(typeof(StarterSaveData));
SaveDataInterface.TryLoadData(string.Empty);

ChiefVisualWaveManager.Instance.JumpPlayState(("Prologue", 0), 0);
```

给 `TryLoadData` 传空字符串，就以新数据开始。

## 存档与读档

库负责读写文件，**保存什么、何时保存由游戏代码决定**。当前位置不会自动记录。

```csharp
SaveDataInterface.SetRawDataPath(Application.persistentDataPath + "/Save/");

// 存档
var data = SaveDataInterface.GetSaveData();
var manager = ChiefVisualWaveManager.Instance;
data.SetSceneID(manager.LastRenderedScenarioID.Value);
data.SetLineIndex(manager.LastRenderedScenarioLineIndex);
SaveDataInterface.TrySaveAsFile();

// 读档（列表从最新的开始）
string[] paths = SaveDataInterface.GetSaveDataPaths();
SaveDataInterface.TryLoadData(paths[0]);
manager.JumpPlayState(SaveDataInterface.GetSaveData().SceneID, 0, true);
```

读档时，全局变量、经过的场景和附加数据会一起恢复。

> **注意** 跳转到某一行只会执行从该行开始的命令。背景和角色由前面的行决定，因此像上例那样从场景开头（第 0 行）重新开始最简单。如果要精确到句子继续，需要把画面状态一并存入附加数据。

## 全局变量

```csharp
var name = SystemResourceInterface.GetGlobalVariableDesc("MainCharacterName").Value;
SystemResourceInterface.SetGlobalVariableValue("Affinity", "3");
```

## 读取剧本

```csharp
ScenarioInterface.GetLine(sceneID, lineIndex, out string line);
ScenarioInterface.GetScenarioLineType(line);
ScenarioOptionReader.Has(line, "Typing");
```
