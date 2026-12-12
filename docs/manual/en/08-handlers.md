# Writing handlers

A handler is a component that takes one line of a script and draws it on screen. There is one abstract class for each kind, and the starter code is in `Assets/VisualWaveStarter/Scripts/`. Change it freely.

![Handlers in drawing order](img/editor-play.png)

## Kinds

| Base class | Commands | Starter implementation |
| --- | --- | --- |
| `IBackgroundHandler` | `BG_` | `StarterBackgroundHandler` |
| `ICharacterHandler` | `CH_`, `DCH_` | `StarterCharacterHandler` |
| `ILineHandler` | `Line_`, `LineBG_` | `StarterLineHandler` |
| `IBranchHandler` | `BCH`, `BCHBG_` | `StarterBranchHandler` (does not handle `BCHBG_`) |
| `IAudioHanlder` | `BGM_`, `SFX_` | `StarterAudioHandler` |
| `ICGEffectHandler` | `CG_` | `StarterCGHandler` |
| `ICustomEffectHandler` | `CustomEF_` | `StarterCustomEffectHandler` |
| `IPropEffectHandler` | `PPEF_`, `DPPEF` | Log only |
| `ICameraEffectHandler` | `CameraEF_` | Log only |
| `IPostProcessHandler` | `PostProcess` | Log only |

> **Note** `IAudioHanlder` is spelled that way in the library. Correcting the spelling stops the code from compiling.

## Rules

- All ten handlers must be **direct children** of `VisualWaveScreenControl`. Their sibling order is the drawing order.
- `ResetElements` and `Dispose` must not throw.
- One component per file, and the file name must match the class name.

## Adding an effect option

To make `?EF_Spin`, for example, inherit the character handler.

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
            // Spin the character command.CharacterResourceID.
        }
    }

    public override void ResetElements() { }
    public override void Dispose() { }
}
```

Where `ExecuteScenarioLine` is `virtual`, as in `ICharacterHandler` and `ILineHandler`, override it as above. For `IAudioHanlder`, `ILineBackgroundHandler` and `IBranchItmHandler`, connect to the **On Execute Scenario Line** event in the Inspector (`m_onExecuteScenarioLine`).

Declare the option in [Custom options](10-custom-options.md) so that the checker and the AI know about it.

## Helpers for shaking and text

The library includes `ShakeMotion` (shaking), `LineMarkup` (turns text styling into TextMeshPro tags), `SceneFader` (transitions), `PortraitFrame` and `CGFocusSequence`.
