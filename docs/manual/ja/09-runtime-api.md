# ランタイム API

進行は `ChiefVisualWaveManager.Instance` が担当します。名前空間は `VisualWaveUnityLib`（Unity 側）と `VisualWaveCoreLib`（台本の解釈）です。

| 呼び出し | すること |
| --- | --- |
| `JumpPlayState((route, id), lineIndex, resetScreen)` | 指定したシーンの指定した行から描画 |
| `RenderVisualWaveScenarioLine()` | 次のセリフか選択肢まで進行 |
| `BIsCommonStepaable()` | クリックで送れるかどうか（選択肢では `false`） |
| `LastRenderedScenarioID`, `LastRenderedScenarioLineIndex` | 現在の位置（保存する値） |
| `ScreenControl` | ハンドラーへのアクセス |

行番号は、そのシーンの `SS#` の行を 0 として数えます。

## 開始の順序

最初のセリフを描く前に、セーブデータを準備します。開始用の `StarterGameDriver` は次の順で行います。

```csharp
SaveDataInterface.SetDefaultSceneID(("Prologue", 0));
SaveDataInterface.SetAdditionalMetaDataType(typeof(StarterSaveData));
SaveDataInterface.SetAdditionalDataType(typeof(StarterSaveData));
SaveDataInterface.TryLoadData(string.Empty);

ChiefVisualWaveManager.Instance.JumpPlayState(("Prologue", 0), 0);
```

`TryLoadData` に空の文字列を渡すと、新しいデータで始まります。

## 保存と読み込み

ファイルの読み書きはライブラリが行いますが、**何をいつ保存するかはゲームのコードが決めます**。現在の位置は自動では記録されません。

```csharp
SaveDataInterface.SetRawDataPath(Application.persistentDataPath + "/Save/");

// 保存
var data = SaveDataInterface.GetSaveData();
var manager = ChiefVisualWaveManager.Instance;
data.SetSceneID(manager.LastRenderedScenarioID.Value);
data.SetLineIndex(manager.LastRenderedScenarioLineIndex);
SaveDataInterface.TrySaveAsFile();

// 読み込み（一覧は新しい順）
string[] paths = SaveDataInterface.GetSaveDataPaths();
SaveDataInterface.TryLoadData(paths[0]);
manager.JumpPlayState(SaveDataInterface.GetSaveData().SceneID, 0, true);
```

読み込むと、グローバル変数、通ったシーン、追加データがまとめて戻ります。

> **注意** 行への移動では、その行以降のコマンドしか実行されません。背景とキャラクターは前の行で決まるため、上の例のようにシーンの先頭（0 行目）からやり直すのが最も簡単です。文単位で再開するには、画面の状態も追加データに保存する必要があります。

## グローバル変数

```csharp
var name = SystemResourceInterface.GetGlobalVariableDesc("MainCharacterName").Value;
SystemResourceInterface.SetGlobalVariableValue("Affinity", "3");
```

## 台本を読む

```csharp
ScenarioInterface.GetLine(sceneID, lineIndex, out string line);
ScenarioInterface.GetScenarioLineType(line);
ScenarioOptionReader.Has(line, "Typing");
```
