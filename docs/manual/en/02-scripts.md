# Script files

A script is a `.vwso` file. A block that starts with `SS#` and ends with `ES` is one scene, and inside it you list what happens on screen from top to bottom.

```vwso
// A line that starts with two slashes is a memo
SS#Prologue_00

BG_00
CH_00_00 ?PS_00
// "Hi!"
Line_00 ?EF_Typing !LA_KO "안녕!"

ES
```

## Three kinds of files

| Extension | Holds | How many |
| --- | --- | --- |
| `.vwso` | Scenes and dialogue | Any number |
| `.vwsor` | List of pictures, sounds and character names | Exactly 1 |
| `.vwsmr` | Global variables, languages | Exactly 1 |

All of them go under `Assets/StreamingAssets/VisualWaveScript/`; subfolders are fine.

## Scene names

The format is `SS#<name>_<number>`. A name cannot contain an underscore (`_`). To group scenes like folders, use `#`.

```vwso
SS#Chapter1#Intro_00
```

## What one click does

A click runs every command up to the next `Line_` (dialogue) or `BCH` (choice) at once. If you write the commands that change the background and place a character before a line, they change together with that line.

## Writing over several lines

Dialogue and choices can be split and indented.

```vwso
Line:
    00
    ?EF_Typing
    // "Write a long line like this, split up."
    !LA_KO "긴 대사는 이렇게 나눠 적습니다."
```

The first value is the character number. To change the expression as well, write two numbers on two lines (character, then expression).

## Checking for mistakes

Ask the AI assistant to run `check_scripts`, or check from the command line. The checker's messages are in Korean.

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --check Assets/StreamingAssets/VisualWaveScript
```
