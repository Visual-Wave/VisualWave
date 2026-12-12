# Dialogue

```vwso
// "Dialogue text"
Line_00 ?EF_Typing !LA_KO "대사 내용"
```

The number after `Line_` is the character who speaks. `?EF_Typing` shows the text one letter at a time; a click while it is typing shows the whole line.

## Styling text

![Text with a different colour](img/02-smile-markup.png)

| What you write | Result |
| --- | --- |
| `<#FFD27A_yellow text>` | Text colour |
| `<48pt_big text>` | Text size (normal is 30pt) |
| `*emphasis*` | 1.25 times larger |
| `\*` | A literal asterisk |

## The main character's name

`[Player]` in a line is replaced with the value of the global variable `MainCharacterName`.

![\[Player\] replaced with a name](img/03-player-name.png)

## Name tags

Names are listed under `##CH_NAME` in the `.vwsor`.

```vwsor
##CH_NAME
CH_00 !LA_KO "하늘"
##CH_NAME
CH_01 !LA_KO !MainCharacterName
##CH_NAME
CH_02 !LA_KO ""
```

`하늘` is the name Haneul. `!VariableName` uses the value of a variable as the name, and an empty string is a narrator with no name.

## Changing the dialogue box

`LineBG_01` switches to prefab 1 under `#LineBG`. Duplicate the default dialogue box prefab (`Starter/LineBackground.prefab`), change its colour and shape, and register it. The prefab needs a `StarterLineBox` component.

## Other languages

1. Declare the code under `#Language` in the `.vwsmr`, for example `LA_EN`.
2. Add the text to the line: `!LA_EN "..."`.
3. In game code, set `StarterKit.Language = "EN"`.

The code after `!LA_` is your choice as long as it has no underscore; these pages use `EN`, `JP` and `ZH`.

> **Caution** A character name is read correctly for one language only. Write the name with the code of the language you display, for example `CH_00 !LA_EN "Haneul"`. A name written only with another code shows an empty name tag. See [Limitations](12-limitations.md).
