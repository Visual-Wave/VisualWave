# 剧本文件

剧本是 `.vwso` 文件。以 `SS#` 开头、以 `ES` 结束的一段就是一个场景，场景内从上到下写出画面上要发生的事。

```vwso
// 以两个斜杠开头的行是备注
SS#Prologue_00

BG_00
CH_00_00 ?PS_00
// “你好！”
Line_00 ?EF_Typing !LA_KO "안녕!"

ES
```

## 三种文件

| 扩展名 | 内容 | 数量 |
| --- | --- | --- |
| `.vwso` | 场景和台词 | 任意多个 |
| `.vwsor` | 图片、声音、角色名列表 | 只能有 1 个 |
| `.vwsmr` | 全局变量、语言 | 只能有 1 个 |

它们都放在 `Assets/StreamingAssets/VisualWaveScript/` 下，可以建子文件夹。

## 场景名称

格式是 `SS#<名称>_<编号>`。名称中不能使用下划线（`_`），想像文件夹那样分组时使用 `#`。

```vwso
SS#Chapter1#Intro_00
```

## 点击一次会发生什么

点击后，直到下一个 `Line_`（台词）或 `BCH`（选项）为止的行会一起执行。把更换背景、让角色登场的行写在台词前面，它们就会和这句台词同时切换。

## 分成多行书写

台词和选项可以缩进后分行书写。

```vwso
Line:
    00
    ?EF_Typing
    // “较长的台词可以像这样分行写。”
    !LA_KO "긴 대사는 이렇게 나눠 적습니다."
```

第一个值是角色编号。如果同时要换表情，把编号写成两行（角色、表情）。

## 检查错误

让 AI 助手运行 `check_scripts`，或在命令行中检查。检查器的提示信息是韩语。

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --check Assets/StreamingAssets/VisualWaveScript
```
