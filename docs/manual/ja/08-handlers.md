# ハンドラーを作る

ハンドラーは、台本の 1 行を受け取って画面に描くコンポーネントです。種類ごとに抽象クラスが 1 つあり、開始用のコードは `Assets/VisualWaveStarter/Scripts/` にあります。自由に書き換えてください。

![描画順に並んだハンドラー](img/editor-play.png)

## 種類

| 基本クラス | 処理するコマンド | 開始用の実装 |
| --- | --- | --- |
| `IBackgroundHandler` | `BG_` | `StarterBackgroundHandler` |
| `ICharacterHandler` | `CH_`, `DCH_` | `StarterCharacterHandler` |
| `ILineHandler` | `Line_`, `LineBG_` | `StarterLineHandler` |
| `IBranchHandler` | `BCH`, `BCHBG_` | `StarterBranchHandler`（`BCHBG_` は未対応） |
| `IAudioHanlder` | `BGM_`, `SFX_` | `StarterAudioHandler` |
| `ICGEffectHandler` | `CG_` | `StarterCGHandler` |
| `ICustomEffectHandler` | `CustomEF_` | `StarterCustomEffectHandler` |
| `IPropEffectHandler` | `PPEF_`, `DPPEF` | ログのみ |
| `ICameraEffectHandler` | `CameraEF_` | ログのみ |
| `IPostProcessHandler` | `PostProcess` | ログのみ |

> **参考** `IAudioHanlder` のつづりはライブラリの名前のままです。直すとコンパイルできません。

## ルール

- 10 種類すべてのハンドラーを `VisualWaveScreenControl` の**直下の子**にします。兄弟の順番が描画順です。
- `ResetElements` と `Dispose` は例外を投げてはいけません。
- コンポーネント 1 つにつきファイル 1 つで、ファイル名とクラス名を同じにします。

## 新しい演出オプションを作る

たとえば `?EF_Spin` を作るには、キャラクターハンドラーを継承します。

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
            // command.CharacterResourceID のキャラクターを回転させます。
        }
    }

    public override void ResetElements() { }
    public override void Dispose() { }
}
```

`ICharacterHandler` や `ILineHandler` のように `ExecuteScenarioLine` が `virtual` のものは、上のようにオーバーライドします。`IAudioHanlder`、`ILineBackgroundHandler`、`IBranchItmHandler` は、インスペクターの **On Execute Scenario Line** イベント（`m_onExecuteScenarioLine`）に接続します。

作ったオプションは[独自オプション](10-custom-options.md)に宣言すると、チェッカーと AI が認識します。

## 揺れと文字の補助

`ShakeMotion`（揺れ）、`LineMarkup`（文字装飾を TextMeshPro のタグに変換）、`SceneFader`（場面転換）、`PortraitFrame`、`CGFocusSequence` がライブラリに含まれています。
