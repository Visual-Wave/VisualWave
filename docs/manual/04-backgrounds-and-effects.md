# 배경, CG, 효과, 소리

![낮 배경](img/04-question.png)
![밤 배경](img/07-night.png)

## 배경

```vwso
BG_01              // 부드럽게 겹치며 바뀜
BG_01 ?EF_Cut      // 즉시 바뀜
BG_01 ?EF_Shiver   // 화면 흔들기
```

배경 그림은 1920 x 1080을 권장합니다. `.vwsor`의 `#BG`에 번호와 경로를 적습니다.

```vwsor
#BG
02 VisualWave/Game/Cafe.png 카페
```

## CG

```vwso
CG_00 ?EF_OnlyCG
```

화면 가득 그림을 보여주고 다음 `BG_`에서 걷힙니다. `?EF_OnlyCG`를 붙이면 캐릭터와 대사창도 치웁니다. 이 옵션은 CG 번호 바로 뒤에 적어야 합니다.

## 장면 전환

시작용 프로젝트에는 검은 화면과 흰 화면에서 걷히는 효과가 있습니다.

![검은 화면에서 밤 장면이 드러나는 중](img/06-fade-to-night.png)

```vwso
CustomEF_00        // 검은 화면에서
CustomEF_01        // 흰 화면에서
```

`#CUSTOMEF`에 프리팹을 더 등록하면 화면에 덮은 뒤 서서히 지웁니다.

## 소리

```vwso
BGM_00             // 배경음 교체 (앞 곡이 줄어든 뒤 다음 곡)
SFX_00             // 효과음 한 번
```

```vwsor
#BGM
00 VisualWave/Game/Theme.ogg 주제곡
#SFX
01 VisualWave/Game/Door.wav 문 여는 소리
```

## 시작용 핸들러가 하지 않는 것

`PPEF_`, `CameraEF_`, `PostProcess`는 Console에 알려 주기만 하고, `BCHBG_`(선택지 창 바꾸기)는 처리하지 않습니다. 필요한 게임에서 핸들러를 만들어 넣습니다.
