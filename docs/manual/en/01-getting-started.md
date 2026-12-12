# Get started

Visual Wave is a Unity package: you write the script in text files, and Unity plays it as a visual novel. A script can be edited in Notepad, so writers can own the story, artists the pictures, and programmers the effect code.

![The starter scene right after installing](img/01-first-line.png)

> **Note** The starter scene, its sample script and the screenshots on this site are in Korean. Replace the text with your own in any language (see "Your first edit" below).

## Requirements

- Unity 6000.0 or later
- A .NET 8 or later runtime, only for the AI assistant (MCP)

## Install

In Unity, open **Window > Package Manager**, click the **+** button in the top left, choose **Install package from git URL**, and paste this address.

```text
https://github.com/Visual-Wave/VisualWave.git?path=/package
```

## Set up in one step

Choose **VisualWave > Setup Project** from the menu. After a short wait the Console shows `[VisualWave] Setup finished`. Then open `Assets/VisualWaveStarter/VisualWaveStarter.unity` and press **Play** to run the starter scene.

![Playing the scene in the Unity editor](img/editor-play.png)

## What gets created

| Location | Contents | Mostly edited by |
| --- | --- | --- |
| `Assets/StreamingAssets/VisualWaveScript/` | Scripts and resource list | Writers |
| `Assets/Resources/VisualWave/Starter/` | Pictures, sounds, dialogue box prefab | Artists |
| `Assets/Resources/VisualWave/Handlers/` | Handler prefabs that draw the screen | Programmers, artists |
| `Assets/VisualWaveStarter/` | Starter handler code and scene | Programmers |
| `.mcp.json`, `.visualwave/` | AI assistant settings | Nobody needs to |

> **Note** Running setup again does not overwrite files that already exist. Your changes stay as they are.

## Your first edit

Open `Prologue.vwso`, change the text inside the quotes of a line of dialogue, and press Play again.

```vwso
CH_00_00 ?PS_00
// "Hi! This is the Visual Wave starter scene."
Line_00 ?EF_Typing !LA_KO "안녕! 여기는 Visual Wave 시작 장면이야."
```

The first command places character 0 with expression 0. The last one types out that character's line. You can type English between the quotes and leave `!LA_KO` as it is; the code only matters once a line carries more than one language (see [Dialogue](05-dialogue.md)).
