# 대사

```vwso
Line_00 ?EF_Typing !LA_KO "대사 내용"
```

`Line_` 뒤의 번호가 말하는 캐릭터입니다. `?EF_Typing`을 붙이면 한 글자씩 나오고, 나오는 도중 클릭하면 전부 보입니다.

## 글자 꾸미기

![색을 바꾼 글자](img/02-smile-markup.png)

| 적는 법 | 결과 |
| --- | --- |
| `<#FFD27A_노란 글자>` | 글자색 |
| `<48pt_큰 글자>` | 글자 크기 (보통 30pt) |
| `*강조*` | 1.25배 크기 |
| `\*` | 별표 그대로 |

## 주인공 이름

대사에 `[Player]`라고 쓰면 전역 변수 `MainCharacterName`의 값으로 바뀝니다.

![\[Player\]가 이름으로 바뀐 모습](img/03-player-name.png)

## 이름표

이름은 `.vwsor`의 `##CH_NAME`에 적습니다.

```vwsor
##CH_NAME
CH_00 !LA_KO "하늘"
##CH_NAME
CH_01 !LA_KO !MainCharacterName
##CH_NAME
CH_02 !LA_KO ""
```

`!변수이름`은 변수 값을 이름으로 씁니다. 빈 문자열은 이름 없는 나레이션입니다.

## 대사창 바꾸기

`LineBG_01`처럼 쓰면 `#LineBG`의 1번 프리팹으로 바뀝니다. 기본 대사창 프리팹(`Starter/LineBackground.prefab`)을 복제해 색과 모양을 바꾼 뒤 등록하면 됩니다. 프리팹에는 `StarterLineBox` 컴포넌트가 있어야 합니다.

## 다른 언어

`.vwsmr`의 `#Language`에 `LA_EN`을 적고, 대사 줄에 `!LA_EN "..."`을 덧붙인 뒤, 게임 코드에서 `StarterKit.Language = "EN"`으로 바꿉니다. 캐릭터 이름은 현재 한 언어만 올바르게 읽습니다. 자세한 내용은 [제한 사항](12-limitations.md)을 보세요.
