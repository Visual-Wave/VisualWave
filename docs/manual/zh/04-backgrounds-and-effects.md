# 背景、CG、效果、声音

![白天背景](img/04-question.png)
![夜晚背景](img/07-night.png)

## 背景

```vwso
BG_01              // 柔和地叠化切换
BG_01 ?EF_Cut      // 立即切换
BG_01 ?EF_Shiver   // 画面晃动
```

背景图片建议使用 1920 x 1080。在 `.vwsor` 的 `#BG` 中写上编号和路径。

```vwsor
#BG
02 VisualWave/Game/Cafe.png 카페
```

## CG

```vwso
CG_00 ?EF_OnlyCG
```

用一张图片铺满画面，到下一个 `BG_` 时撤下。加上 `?EF_OnlyCG` 会同时收起角色和对话框。这个选项必须紧跟在 CG 编号后面。

## 转场

起始项目带有从黑屏和白屏淡入的效果。

![夜晚场景正从黑屏中显现](img/06-fade-to-night.png)

```vwso
CustomEF_00        // 从黑屏
CustomEF_01        // 从白屏
```

在 `#CUSTOMEF` 中再登记预制体，它会盖住画面后逐渐消失。

## 声音

```vwso
BGM_00             // 更换背景音乐（上一首淡出后播放下一首）
SFX_00             // 播放一次音效
```

```vwsor
#BGM
00 VisualWave/Game/Theme.ogg 주제곡
#SFX
01 VisualWave/Game/Door.wav 문 여는 소리
```

## 起始处理器不做的事

`PPEF_`、`CameraEF_`、`PostProcess` 只在 Console 中给出提示，`BCHBG_`（更换选项窗口）不做处理。需要这些功能的游戏请自行编写处理器。
