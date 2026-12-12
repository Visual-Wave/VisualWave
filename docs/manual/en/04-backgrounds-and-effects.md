# Backgrounds, CG, effects, sound

![Day background](img/04-question.png)
![Night background](img/07-night.png)

## Backgrounds

```vwso
BG_01              // cross-fade
BG_01 ?EF_Cut      // change at once
BG_01 ?EF_Shiver   // shake the screen
```

1920 x 1080 is recommended for background pictures. Give each one a number and a path under `#BG` in the `.vwsor`.

```vwsor
#BG
02 VisualWave/Game/Cafe.png 카페
```

## CG

```vwso
CG_00 ?EF_OnlyCG
```

This fills the screen with a picture, which is taken away by the next `BG_`. With `?EF_OnlyCG` the characters and the dialogue box are cleared as well. This option must come right after the CG number.

## Transitions

The starter project has effects that fade in from a black screen and from a white one.

![The night scene appearing from black](img/06-fade-to-night.png)

```vwso
CustomEF_00        // from black
CustomEF_01        // from white
```

Register more prefabs under `#CUSTOMEF`; each one covers the screen and then fades away.

## Sound

```vwso
BGM_00             // change the music (the old track fades out first)
SFX_00             // play a sound effect once
```

```vwsor
#BGM
00 VisualWave/Game/Theme.ogg 주제곡
#SFX
01 VisualWave/Game/Door.wav 문 여는 소리
```

## What the starter handlers leave out

`PPEF_`, `CameraEF_` and `PostProcess` are only reported in the Console, and `BCHBG_` (changing the choice window) is not handled. Write handlers for them in the games that need them.
