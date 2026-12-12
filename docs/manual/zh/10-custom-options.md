# 自定义选项

在游戏中做了新的 `?EF_` 选项后，请写到剧本文件夹的 `visualwave.project.json` 中。否则检查器会警告“未使用的选项”。

```json
{
  "options": [
    { "command": "CH_", "name": "EF_Spin", "summary": "转一圈" },
    { "command": "Line_", "name": "EF_Shout", "summary": "晃动对话框", "detail": "短促一次" }
  ]
}
```

| 字段 | 含义 |
| --- | --- |
| `command` | 可以附加该选项的命令（`CH_`、`BG_`、`Line_`、`BCH`、`CG_` 等） |
| `name` | 去掉 `?` 的名称。以 `(` 或 `_` 结尾表示后面还要接一个值 |
| `summary` | 一行说明 |
| `detail` | 详细说明（可省略） |

文件中可以写 `//` 注释。写入的选项会同时反映到检查器、VS Code 自动补全和 AI 助手中。
