# 사용자 옵션

게임에서 새 `?EF_` 옵션을 만들면 대본 폴더의 `visualwave.project.json`에 적어 둡니다. 적어 두지 않으면 검사기가 "쓰지 않는 옵션"이라고 경고합니다.

```json
{
  "options": [
    { "command": "CH_", "name": "EF_Spin", "summary": "한 바퀴 돌기" },
    { "command": "Line_", "name": "EF_Shout", "summary": "대사창 흔들기", "detail": "짧게 한 번" }
  ]
}
```

| 항목 | 뜻 |
| --- | --- |
| `command` | 옵션을 붙이는 명령 (`CH_`, `BG_`, `Line_`, `BCH`, `CG_` 등) |
| `name` | `?`를 뺀 이름. `(`나 `_`로 끝나면 그 뒤에 값이 이어지는 옵션 |
| `summary` | 한 줄 설명 |
| `detail` | 자세한 설명 (생략 가능) |

파일에는 `//` 주석을 쓸 수 있습니다. 적은 옵션은 검사기, VS Code 자동 완성, AI 도우미에 함께 반영됩니다.
