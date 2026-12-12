# 资源列表

`.vwsor` 说明剧本里的编号对应哪个文件。路径以 `Resources` 文件夹为起点，要写扩展名。

![设置后生成的处理器预制体文件夹](img/editor-project.png)

```vwsor
#BG
00 VisualWave/Starter/Art/Day.png 낮

#CH
##CH_DETAIL
CHSet_1 (660/990)
##CH_NAME
CH_00 !LA_KO "하늘"
##CH_BASIC
00 00 VisualWave/Starter/Art/Haneul_Idle.png 하늘 기본
00 01 VisualWave/Starter/Art/Haneul_Smile.png 하늘 웃음

#LineBG
00 VisualWave/Starter/LineBackground.prefab 기본 대사창

#SFX
00 VisualWave/Starter/Audio/Chime.wav 알림음

#CUSTOMEF
00 VisualWave/Starter/CustomEffect_Black.prefab 검은 화면에서 걷히기

#PRESET
00 (0.0/0.0/0.0)
```

| 区段 | 在剧本中的叫法 | 文件 |
| --- | --- | --- |
| `#BG` | `BG_` | 图片或视频 |
| `##CH_BASIC` | `CH_` | 图片、预制体、`None` |
| `#LineBG` | `LineBG_` | 预制体 |
| `#BranchBG` | `BCHBG_` | 预制体 |
| `#BGM`, `#SFX` | `BGM_`, `SFX_` | 声音 |
| `#PPEFBG`, `#PPEFITEM` | `PPEF_` | 图片 |
| `#CGEF` | `CG_` | 图片或视频 |
| `#CAMERAEF`, `#CUSTOMEF`, `#POSTPROCESSING` | `CameraEF_`, `CustomEF_`, `PostProcess` | 预制体 |
| `#PRESET` | `?PS_` | 坐标 |

行末的说明（如 `낮`“白天”、`하늘 웃음`“Haneul 微笑”）会显示在编辑器自动补全和 AI 助手中。可以用任何语言来写。
