# 시작하기

Visual Wave는 텍스트 파일에 대본을 적으면 Unity에서 비주얼 노벨로 재생하는 패키지입니다. 대본은 메모장으로도 고칠 수 있어서, 기획자는 이야기를, 아티스트는 그림을, 프로그래머는 연출 코드를 나눠 맡을 수 있습니다.

![설치 직후 시작 장면](img/01-first-line.png)

## 필요한 것

- Unity 6000.0 이상
- AI 도우미(MCP)를 쓰려면 .NET 8 이상의 런타임

## 설치

Unity에서 **Window > Package Manager**를 열고 왼쪽 위 **+** 버튼의 **Install package from git URL**을 고른 뒤 아래 주소를 붙여 넣습니다.

```text
https://github.com/Visual-Wave/VisualWave.git?path=/package
```

## 한 번에 설정하기

메뉴에서 **VisualWave > Setup Project**를 누릅니다. 조금 기다리면 Console에 `[VisualWave] Setup finished`가 나옵니다. 그다음 `Assets/VisualWaveStarter/VisualWaveStarter.unity`를 열고 **Play**를 누르면 시작 장면이 재생됩니다.

![Unity 편집기에서 재생한 모습](img/editor-play.png)

## 무엇이 생기나

| 위치 | 내용 | 주로 고치는 사람 |
| --- | --- | --- |
| `Assets/StreamingAssets/VisualWaveScript/` | 대본과 리소스 목록 | 기획자 |
| `Assets/Resources/VisualWave/Starter/` | 그림, 소리, 대사창 프리팹 | 아티스트 |
| `Assets/Resources/VisualWave/Handlers/` | 화면을 그리는 핸들러 프리팹 | 프로그래머, 아티스트 |
| `Assets/VisualWaveStarter/` | 시작용 핸들러 코드와 장면 | 프로그래머 |
| `.mcp.json`, `.visualwave/` | AI 도우미 설정 | 건드리지 않아도 됩니다 |

> **참고** 설정을 다시 실행해도 이미 있는 파일은 덮어쓰지 않습니다. 고친 내용은 그대로 남습니다.

## 첫 수정 해 보기

`Prologue.vwso`를 열어 대사의 따옴표 안을 바꾸고 다시 Play를 누릅니다.

```vwso
CH_00_00 ?PS_00
Line_00 ?EF_Typing !LA_KO "안녕! 여기는 Visual Wave 시작 장면이야."
```

첫 줄은 0번 캐릭터를 0번 표정으로 세우고, 둘째 줄은 그 캐릭터의 대사를 타자 치듯 보여줍니다.
