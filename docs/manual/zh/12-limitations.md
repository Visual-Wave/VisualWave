# 限制事项与问题排查

## 限制事项

- 在一行 `##CH_NAME` 中用多种语言写角色名时，第一种之后的内容会被错误读取。台词可以使用多种语言。
- 剧本是以文件方式从 `StreamingAssets` 读取的，因此在 Android 和 WebGL 上无法直接运行。
- 在分成多行的 `Line:` 中间插入 `//` 备注，备注下面的内容会丢失。请把备注写在 `Line:` 的上一行。
- 执行 `DenialSkip` 会抛出异常。
- 写在选项之外、单独成行的 `!GV_` 会被跳过。
- `CameraEF_`、`PostProcess` 命令没有解析代码，需要在处理器中直接读取该行。
- 起始处理器只接收鼠标点击（触摸）。

## 问题排查

**部分文字显示为方框。** 起始处理器使用电脑上已安装的字体，而它的列表里只有韩文字体（Malgun Gothic 等）。请在 `Assets/VisualWaveStarter/Scripts/StarterKit.cs` 的 `FontFamilies` 最前面添加中文字体（如 `Microsoft YaHei`），或使用自己的 TextMeshPro 字体资源。正式发布的游戏请使用允许随游戏分发的字体。

**图片不显示。** 检查 `.vwsor` 中的路径是否以 `Resources` 文件夹为起点，是否写了扩展名。

**出现 `.vwsor` 或 `.vwsmr` 错误。** 这两种文件各自必须正好有一个。

**点击没有反应。** 检查场景中是否有 `EventSystem`。

**AI 工具中服务器无法启动。** 用 `dotnet --list-runtimes` 确认已安装 .NET 8 及以上，并确认工具是在项目文件夹中打开的。
