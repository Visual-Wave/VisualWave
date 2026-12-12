# Characters

Characters are called by number. `CH_00_01` means "expression 1 of character 0".

![Default expression](img/01-first-line.png)
![Smiling expression](img/02-smile-markup.png)

## Enter, change expression, leave

```vwso
CH_00_00 ?PS_00      // character 0, default expression, centre
CH_00_01 ?PS_00      // the same character, now smiling
CH_00_00 ?PS_01      // move to position 1
DCH_00               // leave
```

An expression number on a dialogue line also changes the expression of that character on screen.

```vwso
// "Good idea!"
Line_00_01 ?EF_Typing !LA_KO "좋은 생각이야!"
```

## Position and size

Positions are listed under `#PRESET` and sizes under `##CH_DETAIL` in the `.vwsor`, and you pick them by number. Coordinates are measured from the bottom centre of a 1920 x 1080 screen.

![Moved to position 1, on the left](img/09-moved.png)

```vwsor
#PRESET
00 (0.0/0.0/0.0)
01 (-500.0/0.0/0.0)

##CH_DETAIL
CHSet_1 (660/990)
```

`?SZ_2` selects the size `CHSet_2`. Without it, `CHSet_1` is used.

## Shaking

| Option | Movement | Fits |
| --- | --- | --- |
| `?EF_Shiver` | A short, quick tremble | Cold, surprise, anger |
| `?EF_Sway` | Slow side to side | Drunkenness, hesitation |
| `?EF_Hop` | A hop upward | Joy, a warm welcome |

```vwso
CH_00_00 ?PS_00 ?EF_Hop
```

## Adding a character (artists)

> **Tip** Draw every expression on a canvas of the same size, in the same position, so the body does not jump when the expression changes.

1. Put transparent PNG files under `Assets/Resources/VisualWave/`. For tall pictures, a 2:3 ratio matches the starter size.
2. Add the name and expressions to the `.vwsor`. Paths start at the `Resources` folder and include the extension.

```vwsor
##CH_NAME
CH_03 !LA_KO "바다"
##CH_BASIC
03 00 VisualWave/Game/Bada_Idle.png 바다 기본
03 01 VisualWave/Game/Bada_Smile.png 바다 웃음
```

`바다` is the name shown on screen (Bada), and the words at the end of the lines are descriptions ("default", "smiling"). Now the script calls the character with `CH_03_00 ?PS_00`.

If you give a prefab (`.prefab`) instead of a picture, you can use animated characters. A path of `None` makes a speaker with a name and no picture, such as the main character or a narrator.
