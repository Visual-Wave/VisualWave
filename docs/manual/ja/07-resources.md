# リソース一覧

`.vwsor` は、台本の番号がどのファイルを指すかを示す一覧です。パスは `Resources` フォルダーを基準に、拡張子まで書きます。

![設定後にできるハンドラープレハブのフォルダー](img/editor-project.png)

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

| 区分 | 台本での呼び方 | ファイル |
| --- | --- | --- |
| `#BG` | `BG_` | 絵または映像 |
| `##CH_BASIC` | `CH_` | 絵、プレハブ、`None` |
| `#LineBG` | `LineBG_` | プレハブ |
| `#BranchBG` | `BCHBG_` | プレハブ |
| `#BGM`, `#SFX` | `BGM_`, `SFX_` | 音 |
| `#PPEFBG`, `#PPEFITEM` | `PPEF_` | 絵 |
| `#CGEF` | `CG_` | 絵または映像 |
| `#CAMERAEF`, `#CUSTOMEF`, `#POSTPROCESSING` | `CameraEF_`, `CustomEF_`, `PostProcess` | プレハブ |
| `#PRESET` | `?PS_` | 座標 |

行末の説明（`낮`「昼」、`하늘 웃음`「ハヌル 笑顔」など）は、エディターの自動補完と AIアシスタントに表示されます。好きな言語で書けます。
