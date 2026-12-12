# Resource list

The `.vwsor` tells which file each number in a script stands for. Paths start at the `Resources` folder and include the extension.

![Handler prefab folder created by setup](img/editor-project.png)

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

| Section | Called in a script as | Files |
| --- | --- | --- |
| `#BG` | `BG_` | Picture or video |
| `##CH_BASIC` | `CH_` | Picture, prefab, `None` |
| `#LineBG` | `LineBG_` | Prefab |
| `#BranchBG` | `BCHBG_` | Prefab |
| `#BGM`, `#SFX` | `BGM_`, `SFX_` | Sound |
| `#PPEFBG`, `#PPEFITEM` | `PPEF_` | Picture |
| `#CGEF` | `CG_` | Picture or video |
| `#CAMERAEF`, `#CUSTOMEF`, `#POSTPROCESSING` | `CameraEF_`, `CustomEF_`, `PostProcess` | Prefab |
| `#PRESET` | `?PS_` | Coordinates |

The description at the end of a line, such as `낮` ("day") or `하늘 웃음` ("Haneul, smiling"), is shown by editor autocomplete and by the AI assistant. Write your own in any language.
