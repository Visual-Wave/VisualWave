# AI 助手（MCP）

完成设置后，项目中会登记一个 MCP 服务器。**在 Unity 项目文件夹中**打开 Claude Code 等支持 MCP 的工具，AI 就会阅读本手册，一边检查剧本一边工作。

> **说明** 服务器内置的手册和服务器的提示信息是韩语。你用中文提问也没有问题。

## 可以这样提要求

- “写一个 Haneul 在咖啡馆倾诉烦恼的场景。”
- “让好感度随选项上升，达到 3 以上时显示隐藏选项。”
- “做一个 `?EF_Spin` 演出效果。”
- “检查剧本里有没有错误。”

## AI 使用的工具

| 工具 | 作用 |
| --- | --- |
| `list_manual_topics`, `read_manual`, `search_manual` | 阅读本手册 |
| `get_syntax` | 命令语法和选项（含自定义选项） |
| `list_resources` | 可用的背景、角色、表情、位置编号 |
| `list_scenes` | 场景列表 |
| `check_scripts` | 检查剧本 |

## 设置文件

项目根目录的 `.mcp.json` 用 `dotnet` 运行 `.visualwave/server/` 中的服务器。第一次打开时，如果工具询问是否信任该服务器，请选择允许。

更新包之后，请再次点击 **VisualWave > Install AI Server (MCP)**。`.visualwave/` 随时可以重新生成，因此不纳入 git。

在其他 MCP 工具中，请自行登记同样的命令。

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --mcp Assets/StreamingAssets/VisualWaveScript
```
