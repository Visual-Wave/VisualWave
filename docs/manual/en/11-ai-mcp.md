# AI assistant (MCP)

Setup registers an MCP server in your project. Open a tool that supports MCP, such as Claude Code, **in the Unity project folder**, and the AI reads this manual and checks the scripts as it works.

> **Note** The copy of the manual inside the server, and the server's messages, are in Korean. You can still ask in English.

## Things to ask

- "Write a script for a scene where Haneul shares a worry at a café."
- "Raise affinity depending on the choice, and show a secret choice at 3 or more."
- "Make a `?EF_Spin` effect."
- "Check the scripts for errors."

## Tools the AI uses

| Tool | What it does |
| --- | --- |
| `list_manual_topics`, `read_manual`, `search_manual` | Read this manual |
| `get_syntax` | Command syntax and options (custom options included) |
| `list_resources` | Available backgrounds, characters, expressions and position numbers |
| `list_scenes` | List of scenes |
| `check_scripts` | Check the scripts |

## Settings file

`.mcp.json` in the project root runs the server in `.visualwave/server/` with `dotnet`. If your tool asks whether to trust this server the first time you open the folder, allow it.

After updating the package, run **VisualWave > Install AI Server (MCP)** again. `.visualwave/` can be recreated at any time, so it is left out of git.

In other MCP tools, register the same command yourself.

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --mcp Assets/StreamingAssets/VisualWaveScript
```
