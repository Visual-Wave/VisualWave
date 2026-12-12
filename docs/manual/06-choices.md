# 선택지와 분기

![선택지 두 개](img/05-choices.png)

```vwso
Line_00 ?EF_Typing !LA_KO "이제 어디로 갈까?"
BCH ?JMP_Night_00 !LA_KO "밤 장면으로 간다"
BCH ?JMP_Prologue_00 !LA_KO "처음부터 다시 본다"
```

연달아 적은 `BCH`가 한 번에 나옵니다. `?JMP_`는 고르면 이동할 장면이고, 없으면 바로 다음 줄로 넘어갑니다.

## 변수 바꾸기

변수는 `.vwsmr`에 먼저 선언합니다.

```vwsmr
#GlobalVariable
Affinity !Type_Int "0"
HasKey !Type_Bool "False"
```

선택지 안에서 `!GV_<이름>_<Plus|Minus|Set>_"값"`으로 바꿉니다.

```vwso
BCH:
    ?JMP_Kind_00
    !GV_Affinity_Plus_"1"
    !LA_KO "도와준다"
```

> **주의** 변수 이름에는 밑줄(`_`)을 쓸 수 없습니다.

## 조건이 맞을 때만 보이기

```vwso
BCH ?CD_[!GV_Affinity >= "3"] ?JMP_Secret_00 !LA_KO "비밀을 묻는다"
```

연산자는 `== != < > <= >=`이며 적어도 한쪽은 `!GV_변수`여야 합니다. 문자열과 참/거짓은 `==`, `!=`만 됩니다.

## 대사창 숨기기

`?LineBackground_False`를 붙이면 선택지가 나오는 동안 대사창이 사라집니다.

## 선택 없이 이동

```vwso
JMP_Night_00
```
