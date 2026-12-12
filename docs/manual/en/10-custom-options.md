# Custom options

When your game adds a new `?EF_` option, list it in `visualwave.project.json` in the script folder. Otherwise the checker warns about an option that is never used.

```json
{
  "options": [
    { "command": "CH_", "name": "EF_Spin", "summary": "Spin once" },
    { "command": "Line_", "name": "EF_Shout", "summary": "Shake the dialogue box", "detail": "Once, briefly" }
  ]
}
```

| Field | Meaning |
| --- | --- |
| `command` | The command the option goes on (`CH_`, `BG_`, `Line_`, `BCH`, `CG_` and so on) |
| `name` | The name without `?`. A name ending in `(` or `_` takes a value after it |
| `summary` | A one-line description |
| `detail` | A longer description (optional) |

The file may contain `//` comments. The options you list are picked up by the checker, by VS Code autocomplete and by the AI assistant.
