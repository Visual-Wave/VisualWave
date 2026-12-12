# 대본 파일

대본은 `.vwso` 파일입니다. `SS#`로 시작해 `ES`로 끝나는 덩어리 하나가 장면 하나이고, 장면 안에는 화면에서 일어날 일을 위에서 아래로 적습니다.

```vwso
// 슬래시 두 개로 시작하는 줄은 메모입니다
SS#Prologue_00

BG_00
CH_00_00 ?PS_00
Line_00 ?EF_Typing !LA_KO "안녕!"

ES
```

## 세 가지 파일

| 확장자 | 담는 것 | 개수 |
| --- | --- | --- |
| `.vwso` | 장면과 대사 | 여러 개 |
| `.vwsor` | 그림, 소리, 캐릭터 이름 목록 | 딱 1개 |
| `.vwsmr` | 전역 변수, 언어 | 딱 1개 |

모두 `Assets/StreamingAssets/VisualWaveScript/` 아래에 두며, 하위 폴더를 만들어도 됩니다.

## 장면 이름

`SS#<이름>_<번호>` 형식입니다. 이름에는 밑줄(`_`)을 쓸 수 없고, 폴더처럼 나누고 싶으면 `#`을 씁니다.

```vwso
SS#Chapter1#Intro_00
```

## 클릭 한 번에 일어나는 일

클릭하면 다음 `Line_`(대사)이나 `BCH`(선택지)까지의 줄이 한꺼번에 실행됩니다. 배경을 바꾸고 캐릭터를 세우는 줄을 대사 앞에 적으면 그 대사와 동시에 바뀝니다.

## 여러 줄로 쓰기

대사와 선택지는 들여쓰기해서 나눠 적을 수 있습니다.

```vwso
Line:
    00
    ?EF_Typing
    !LA_KO "긴 대사는 이렇게 나눠 적습니다."
```

첫 줄은 캐릭터 번호이고, 표정까지 바꾸려면 번호를 두 줄로(캐릭터, 표정) 적습니다.

## 검사하기

오타는 AI 도우미에게 `check_scripts`를 시키거나 명령줄에서 확인합니다.

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --check Assets/StreamingAssets/VisualWaveScript
```
