# 핸들러 만들기

핸들러는 대본 한 줄을 받아 화면에 그리는 컴포넌트입니다. 종류마다 추상 클래스가 하나씩 있고, 시작용 코드는 `Assets/VisualWaveStarter/Scripts/`에 있습니다. 자유롭게 고치세요.

![화면 순서대로 놓인 핸들러](img/editor-play.png)

## 종류

| 기본 클래스 | 처리하는 명령 | 시작용 구현 |
| --- | --- | --- |
| `IBackgroundHandler` | `BG_` | `StarterBackgroundHandler` |
| `ICharacterHandler` | `CH_`, `DCH_` | `StarterCharacterHandler` |
| `ILineHandler` | `Line_`, `LineBG_` | `StarterLineHandler` |
| `IBranchHandler` | `BCH`, `BCHBG_` | `StarterBranchHandler` (`BCHBG_`는 처리하지 않음) |
| `IAudioHanlder` | `BGM_`, `SFX_` | `StarterAudioHandler` |
| `ICGEffectHandler` | `CG_` | `StarterCGHandler` |
| `ICustomEffectHandler` | `CustomEF_` | `StarterCustomEffectHandler` |
| `IPropEffectHandler` | `PPEF_`, `DPPEF` | 로그만 |
| `ICameraEffectHandler` | `CameraEF_` | 로그만 |
| `IPostProcessHandler` | `PostProcess` | 로그만 |

> **참고** `IAudioHanlder`의 철자는 라이브러리 이름 그대로입니다. 고쳐 쓰면 컴파일되지 않습니다.

## 규칙

- 열 가지 핸들러가 모두 `VisualWaveScreenControl`의 **바로 아래 자식**으로 있어야 합니다. 형제 순서가 그려지는 순서입니다.
- `ResetElements`와 `Dispose`는 예외를 던지지 않아야 합니다.
- 컴포넌트 하나에 파일 하나, 파일 이름과 클래스 이름이 같아야 합니다.

## 새 연출 옵션 만들기

예를 들어 `?EF_Spin`을 만들려면 캐릭터 핸들러를 상속합니다.

```csharp
using UnityEngine;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

public sealed class SpinCharacterHandler : ICharacterHandler
{
    public override void ExecuteScenarioLine(in string line)
    {
        base.ExecuteScenarioLine(line);

        if (ScenarioTokenParser.CharacterCommand.TryParseCommand(line, out var command)
            && ScenarioOptionReader.Has(line, "Spin"))
        {
            // command.CharacterResourceID 캐릭터를 돌립니다.
        }
    }

    public override void ResetElements() { }
    public override void Dispose() { }
}
```

`ICharacterHandler`, `ILineHandler`처럼 `ExecuteScenarioLine`이 `virtual`인 것은 위처럼 재정의합니다. `IAudioHanlder`, `ILineBackgroundHandler`, `IBranchItmHandler`는 인스펙터의 **On Execute Scenario Line** 이벤트(`m_onExecuteScenarioLine`)에 연결합니다.

만든 옵션은 [사용자 옵션](10-custom-options.md)에 선언하면 검사기와 AI가 알게 됩니다.

## 흔들기와 글자 도우미

`ShakeMotion`(흔들기), `LineMarkup`(대사 꾸밈을 TextMeshPro 태그로), `SceneFader`(장면 전환), `PortraitFrame`, `CGFocusSequence`가 라이브러리에 들어 있습니다.
