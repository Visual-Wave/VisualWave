# 快速开始

Visual Wave 是一个 Unity 包：把剧本写在文本文件里，Unity 就会把它作为视觉小说播放。剧本用记事本就能修改，因此策划负责故事，美术负责图片，程序员负责演出代码，可以分工进行。

![安装后的起始场景](img/01-first-line.png)

> **说明** 起始场景、示例剧本和本站截图都是韩语。文字可以换成任何语言（见下方“第一次修改”）。

## 环境要求

- Unity 6000.0 及以上
- 使用 AI 助手（MCP）时需要 .NET 8 及以上的运行时

## 安装

在 Unity 中打开 **Window > Package Manager**，点击左上角的 **+** 按钮，选择 **Install package from git URL**，粘贴下面的地址。

```text
https://github.com/Visual-Wave/VisualWave.git?path=/package
```

## 一键设置

在菜单中点击 **VisualWave > Setup Project**。稍等片刻，Console 中会出现 `[VisualWave] Setup finished`。然后打开 `Assets/VisualWaveStarter/VisualWaveStarter.unity`，按下 **Play**，起始场景就会播放。

![在 Unity 编辑器中播放的画面](img/editor-play.png)

## 会生成什么

| 位置 | 内容 | 主要由谁修改 |
| --- | --- | --- |
| `Assets/StreamingAssets/VisualWaveScript/` | 剧本和资源列表 | 策划 |
| `Assets/Resources/VisualWave/Starter/` | 图片、声音、对话框预制体 | 美术 |
| `Assets/Resources/VisualWave/Handlers/` | 绘制画面的处理器预制体 | 程序员、美术 |
| `Assets/VisualWaveStarter/` | 起始用的处理器代码和场景 | 程序员 |
| `.mcp.json`, `.visualwave/` | AI 助手设置 | 无需改动 |

> **说明** 再次运行设置不会覆盖已有文件，你的修改会原样保留。

## 第一次修改

打开 `Prologue.vwso`，改掉某句台词引号里的内容，然后再次按 Play。

```vwso
CH_00_00 ?PS_00
// “你好！这里是 Visual Wave 的起始场景。”
Line_00 ?EF_Typing !LA_KO "안녕! 여기는 Visual Wave 시작 장면이야."
```

第一行让 0 号角色以 0 号表情登场，最后一行以打字效果显示该角色的台词。引号里直接写中文、保留 `!LA_KO` 也可以；只有当一行里写了多种语言时，这个代码才起作用（见[对话](05-dialogue.md)）。不过起始项目使用的是韩文字体，部分汉字会显示为方框（见[限制事项](12-limitations.md)）。
