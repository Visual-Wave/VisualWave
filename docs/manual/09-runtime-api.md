# 런타임 API

진행은 `ChiefVisualWaveManager.Instance`가 맡습니다. 네임스페이스는 `VisualWaveUnityLib`(Unity 쪽)와 `VisualWaveCoreLib`(대본 해석)입니다.

| 부르는 것 | 하는 일 |
| --- | --- |
| `JumpPlayState((route, id), lineIndex, resetScreen)` | 지정한 장면의 지정한 줄부터 그리기 |
| `RenderVisualWaveScenarioLine()` | 다음 대사나 선택지까지 진행 |
| `BIsCommonStepaable()` | 클릭으로 넘길 수 있는지 (선택지에서는 `false`) |
| `LastRenderedScenarioID`, `LastRenderedScenarioLineIndex` | 지금 위치 (저장할 값) |
| `ScreenControl` | 핸들러 접근 |

줄 번호는 그 장면의 `SS#` 줄을 0으로 셉니다.

## 시작 순서

대사를 처음 그리기 전에 저장 데이터를 준비해야 합니다. 시작용 `StarterGameDriver`가 하는 순서입니다.

```csharp
SaveDataInterface.SetDefaultSceneID(("Prologue", 0));
SaveDataInterface.SetAdditionalMetaDataType(typeof(StarterSaveData));
SaveDataInterface.SetAdditionalDataType(typeof(StarterSaveData));
SaveDataInterface.TryLoadData(string.Empty);

ChiefVisualWaveManager.Instance.JumpPlayState(("Prologue", 0), 0);
```

`TryLoadData`에 빈 문자열을 주면 새 데이터로 시작합니다.

## 저장과 불러오기

라이브러리는 파일 읽기와 쓰기를 맡고, **무엇을 언제 저장할지는 게임 코드가 정합니다**. 현재 위치는 자동으로 기록되지 않습니다.

```csharp
SaveDataInterface.SetRawDataPath(Application.persistentDataPath + "/Save/");

// 저장
var data = SaveDataInterface.GetSaveData();
var manager = ChiefVisualWaveManager.Instance;
data.SetSceneID(manager.LastRenderedScenarioID.Value);
data.SetLineIndex(manager.LastRenderedScenarioLineIndex);
SaveDataInterface.TrySaveAsFile();

// 불러오기 (목록은 최신 것부터)
string[] paths = SaveDataInterface.GetSaveDataPaths();
SaveDataInterface.TryLoadData(paths[0]);
manager.JumpPlayState(SaveDataInterface.GetSaveData().SceneID, 0, true);
```

불러오면 전역 변수, 지나온 장면, 추가 데이터가 함께 돌아옵니다.

> **주의** 줄 이동은 그 줄부터의 명령만 실행합니다. 배경과 캐릭터는 앞 줄에서 정해지므로, 위 예시처럼 장면의 처음(0번 줄)에서 다시 시작하는 것이 가장 간단합니다. 문장 단위로 이어 하려면 화면 상태를 추가 데이터에 함께 저장해야 합니다.

## 전역 변수

```csharp
var name = SystemResourceInterface.GetGlobalVariableDesc("MainCharacterName").Value;
SystemResourceInterface.SetGlobalVariableValue("Affinity", "3");
```

## 대본 읽기

```csharp
ScenarioInterface.GetLine(sceneID, lineIndex, out string line);
ScenarioInterface.GetScenarioLineType(line);
ScenarioOptionReader.Has(line, "Typing");
```
