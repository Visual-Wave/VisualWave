# AI 도우미 (MCP)

설정을 마치면 프로젝트에 MCP 서버가 등록됩니다. Claude Code 같은 MCP 지원 도구를 **Unity 프로젝트 폴더에서** 열면, AI가 이 매뉴얼을 읽고 대본을 검사하면서 작업합니다.

## 이렇게 부탁해 보세요

- "카페에서 하늘이가 고민을 털어놓는 장면을 대본으로 써 줘."
- "선택지에 따라 호감도가 오르게 하고, 3 이상이면 비밀 선택지가 보이게 해 줘."
- "`?EF_Spin` 연출을 만들어 줘."
- "대본에 오류가 있는지 검사해 줘."

## AI가 쓰는 도구

| 도구 | 하는 일 |
| --- | --- |
| `list_manual_topics`, `read_manual`, `search_manual` | 이 매뉴얼 읽기 |
| `get_syntax` | 명령 문법과 옵션 (사용자 옵션 포함) |
| `list_resources` | 쓸 수 있는 배경, 캐릭터, 표정, 위치 번호 |
| `list_scenes` | 장면 목록 |
| `check_scripts` | 대본 검사 |

## 설정 파일

프로젝트 루트의 `.mcp.json`이 `.visualwave/server/`의 서버를 `dotnet`으로 실행합니다. 처음 열 때 도구가 이 서버를 신뢰할지 물어보면 허용해야 합니다.

패키지를 업데이트했으면 **VisualWave > Install AI Server (MCP)**를 다시 누릅니다. `.visualwave/`는 언제든 다시 만들 수 있어서 git에서 제외됩니다.

다른 MCP 도구에서는 같은 명령을 직접 등록합니다.

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --mcp Assets/StreamingAssets/VisualWaveScript
```
