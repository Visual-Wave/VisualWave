# 对话

```vwso
// “台词内容”
Line_00 ?EF_Typing !LA_KO "대사 내용"
```

`Line_` 后面的编号是说话的角色。加上 `?EF_Typing` 会逐字显示，显示过程中点击则整句出现。

## 文字样式

![改变颜色的文字](img/02-smile-markup.png)

| 写法 | 结果 |
| --- | --- |
| `<#FFD27A_黄色文字>` | 文字颜色 |
| `<48pt_大号文字>` | 文字大小（通常为 30pt） |
| `*强调*` | 1.25 倍大小 |
| `\*` | 原样显示星号 |

## 主角名字

台词中写 `[Player]`，会替换为全局变量 `MainCharacterName` 的值。

![\[Player\] 被替换成名字的画面](img/03-player-name.png)

## 名字栏

名字写在 `.vwsor` 的 `##CH_NAME` 中。

```vwsor
##CH_NAME
CH_00 !LA_KO "하늘"
##CH_NAME
CH_01 !LA_KO !MainCharacterName
##CH_NAME
CH_02 !LA_KO ""
```

`하늘` 是名字 Haneul。`!变量名` 表示用变量的值作名字，空字符串表示没有名字的旁白。

## 更换对话框

写 `LineBG_01` 会切换为 `#LineBG` 中的 1 号预制体。复制默认对话框预制体（`Starter/LineBackground.prefab`），改好颜色和外形后登记即可。预制体上需要有 `StarterLineBox` 组件。

## 其他语言

1. 在 `.vwsmr` 的 `#Language` 中声明代码，例如 `LA_ZH`。
2. 在台词行中追加 `!LA_ZH "..."`。
3. 在游戏代码中设置 `StarterKit.Language = "ZH"`。

`!LA_` 后面的代码只要不含下划线就可以自己决定；本文档使用 `EN`、`JP`、`ZH`。

> **注意** 角色名只能正确读取一种语言。请用你要显示的语言的代码来写名字，例如 `CH_00 !LA_ZH "Haneul"`。如果名字只用别的代码写，名字栏会是空的。见[限制事项](12-limitations.md)。
