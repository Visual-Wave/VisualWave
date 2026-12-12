# Visual Wave

텍스트 대본으로 비주얼 노벨을 만드는 Unity 6 패키지입니다.

![시작 장면](https://visual-wave.github.io/VisualWave/img/02-smile-markup.png)

- 문서: [한국어](https://visual-wave.github.io/VisualWave/) · [English](https://visual-wave.github.io/VisualWave/en/) · [日本語](https://visual-wave.github.io/VisualWave/ja/) · [简体中文](https://visual-wave.github.io/VisualWave/zh/)
- 설치 (Package Manager의 git URL): `https://github.com/Visual-Wave/VisualWave.git?path=/package`

## 저장소 구조

| 폴더 | 내용 |
| --- | --- |
| `package/` | Unity 패키지 (`com.visual-wave.visualwave`) |
| `src/VisualWaveCoreLib/` | 대본 해석 라이브러리 |
| `src/VisualWaveUnityLib/` | Unity 런타임 라이브러리 |
| `src/VisualWaveServer/` | 언어 서버 겸 MCP 서버 |
| `docs/manual/` | 매뉴얼. 웹사이트와 MCP 서버가 함께 씁니다 |
| `site/`, `tools/build_site.py` | 문서 사이트 |

## 빌드

```powershell
dotnet build src/VisualWaveCoreLib -c Release
```

```powershell
dotnet build src/VisualWaveUnityLib -c Release -p:UnityProject=<UnityEngine.UI.dll이 컴파일된 Unity 프로젝트 경로>
```

두 DLL과 XML 파일을 `package/Runtime/Plugins/`에 복사합니다.

매뉴얼이나 서버를 고쳤으면 서버를 다시 게시합니다.

```powershell
dotnet publish src/VisualWaveServer -c Release -o package/Server~ -p:UseAppHost=false -p:DebugType=none
```

사이트를 로컬에서 만들려면 다음을 실행합니다.

```powershell
python tools/build_site.py
```

## 라이선스

[MIT](LICENSE)
