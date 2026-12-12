# 编写处理器

处理器是接收一行剧本并把它画到画面上的组件。每种类型对应一个抽象类，起始代码位于 `Assets/VisualWaveStarter/Scripts/`，可以自由修改。

![按绘制顺序排列的处理器](img/editor-play.png)

## 类型

| 基类 | 处理的命令 | 起始实现 |
| --- | --- | --- |
| `IBackgroundHandler` | `BG_` | `StarterBackgroundHandler` |
| `ICharacterHandler` | `CH_`, `DCH_` | `StarterCharacterHandler` |
| `ILineHandler` | `Line_`, `LineBG_` | `StarterLineHandler` |
| `IBranchHandler` | `BCH`, `BCHBG_` | `StarterBranchHandler`（不处理 `BCHBG_`） |
| `IAudioHanlder` | `BGM_`, `SFX_` | `StarterAudioHandler` |
| `ICGEffectHandler` | `CG_` | `StarterCGHandler` |
| `ICustomEffectHandler` | `CustomEF_` | `StarterCustomEffectHandler` |
| `IPropEffectHandler` | `PPEF_`, `DPPEF` | 仅输出日志 |
| `ICameraEffectHandler` | `CameraEF_` | 仅输出日志 |
| `IPostProcessHandler` | `PostProcess` | 仅输出日志 |

> **说明** `IAudioHanlder` 的拼写就是库中的名称。改正拼写会导致无法编译。

## 规则

- 十种处理器都必须是 `VisualWaveScreenControl` 的**直接子对象**。同级顺序就是绘制顺序。
- `ResetElements` 和 `Dispose` 不能抛出异常。
- 一个组件一个文件，文件名要与类名一致。

## 制作新的演出选项

例如要做 `?EF_Spin`，继承角色处理器即可。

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
            // 旋转 command.CharacterResourceID 对应的角色。
        }
    }

    public override void ResetElements() { }
    public override void Dispose() { }
}
```

像 `ICharacterHandler`、`ILineHandler` 这样 `ExecuteScenarioLine` 为 `virtual` 的类，按上面的方式重写。`IAudioHanlder`、`ILineBackgroundHandler`、`IBranchItmHandler` 则连接到 Inspector 中的 **On Execute Scenario Line** 事件（`m_onExecuteScenarioLine`）。

做好的选项在[自定义选项](10-custom-options.md)中声明后，检查器和 AI 就能识别。

## 晃动与文字辅助

库中包含 `ShakeMotion`（晃动）、`LineMarkup`（把文字样式转换为 TextMeshPro 标签）、`SceneFader`（转场）、`PortraitFrame`、`CGFocusSequence`。
