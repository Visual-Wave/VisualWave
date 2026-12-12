# Limitations and troubleshooting

## Limitations

- If one `##CH_NAME` line gives a character name in several languages, everything after the first is read wrongly. Dialogue can carry several languages.
- Scripts are read as files from `StreamingAssets`, so they do not work as they are on Android or WebGL.
- A `//` memo inside a `Line:` block written over several lines drops everything below it. Put the memo above `Line:`.
- Running `DenialSkip` throws an exception.
- A `!GV_` line on its own, outside a choice, is skipped.
- `CameraEF_` and `PostProcess` have no parsing code. The handler has to read the line itself.
- The starter handlers accept only mouse clicks (touch).

## Troubleshooting

**Some characters show as boxes.** The starter handlers use a font installed on the computer, and their list holds only Korean fonts (Malgun Gothic and others). For another script, add a suitable font family to the front of `FontFamilies` in `Assets/VisualWaveStarter/Scripts/StarterKit.cs`, or use your own TextMeshPro font asset. For a game you release, use a font you have the right to ship.

**A picture does not appear.** Check that the path in the `.vwsor` starts at the `Resources` folder and includes the extension.

**You get a `.vwsor` or `.vwsmr` error.** There must be exactly one file of each.

**Clicking does nothing.** Check that the scene has an `EventSystem`.

**The server does not start in the AI tool.** Check with `dotnet --list-runtimes` that .NET 8 or later is installed, and that the tool was opened in the project folder.
