# 리소스 목록

`.vwsor`는 대본의 번호가 어떤 파일인지 알려 주는 목록입니다. 경로는 `Resources` 폴더를 기준으로 확장자까지 적습니다.

![설정 후 생기는 핸들러 프리팹 폴더](img/editor-project.png)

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

| 구역 | 대본에서 부르는 말 | 파일 |
| --- | --- | --- |
| `#BG` | `BG_` | 그림 또는 영상 |
| `##CH_BASIC` | `CH_` | 그림, 프리팹, `None` |
| `#LineBG` | `LineBG_` | 프리팹 |
| `#BranchBG` | `BCHBG_` | 프리팹 |
| `#BGM`, `#SFX` | `BGM_`, `SFX_` | 소리 |
| `#PPEFBG`, `#PPEFITEM` | `PPEF_` | 그림 |
| `#CGEF` | `CG_` | 그림 또는 영상 |
| `#CAMERAEF`, `#CUSTOMEF`, `#POSTPROCESSING` | `CameraEF_`, `CustomEF_`, `PostProcess` | 프리팹 |
| `#PRESET` | `?PS_` | 좌표 |

줄 끝의 설명(`낮`, `하늘 웃음`)은 편집기 자동 완성과 AI 도우미가 보여줍니다.
