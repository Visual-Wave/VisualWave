# Choices and branches

![Two choices](img/05-choices.png)

```vwso
// "Where shall we go now?"
Line_00 ?EF_Typing !LA_KO "이제 어디로 갈까?"
// "Go to the night scene"
BCH ?JMP_Night_00 !LA_KO "밤 장면으로 간다"
// "Start over from the beginning"
BCH ?JMP_Prologue_00 !LA_KO "처음부터 다시 본다"
```

`BCH` commands written one after another appear together. `?JMP_` names the scene to move to when the choice is picked; without it the script continues on the next line.

## Changing variables

Declare variables in the `.vwsmr` first.

```vwsmr
#GlobalVariable
Affinity !Type_Int "0"
HasKey !Type_Bool "False"
```

Change them inside a choice with `!GV_<name>_<Plus|Minus|Set>_"value"`.

```vwso
// "I'll help"
BCH:
    ?JMP_Kind_00
    !GV_Affinity_Plus_"1"
    !LA_KO "도와준다"
```

> **Caution** A variable name cannot contain an underscore (`_`).

## Showing a choice only when a condition is met

```vwso
// "Ask about the secret"
BCH ?CD_[!GV_Affinity >= "3"] ?JMP_Secret_00 !LA_KO "비밀을 묻는다"
```

The operators are `== != < > <= >=`, and at least one side must be a `!GV_variable`. Strings and true/false values allow only `==` and `!=`.

## Hiding the dialogue box

With `?LineBackground_False`, the dialogue box disappears while the choices are shown.

## Moving without a choice

```vwso
JMP_Night_00
```
