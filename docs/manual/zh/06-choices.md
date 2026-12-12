# 选项与分支

![两个选项](img/05-choices.png)

```vwso
// “接下来去哪里呢？”
Line_00 ?EF_Typing !LA_KO "이제 어디로 갈까?"
// “去夜晚场景”
BCH ?JMP_Night_00 !LA_KO "밤 장면으로 간다"
// “从头再看一遍”
BCH ?JMP_Prologue_00 !LA_KO "처음부터 다시 본다"
```

连续写的 `BCH` 会一起出现。`?JMP_` 指定选中后跳转的场景；不写则直接进入下一行。

## 修改变量

变量要先在 `.vwsmr` 中声明。

```vwsmr
#GlobalVariable
Affinity !Type_Int "0"
HasKey !Type_Bool "False"
```

在选项里用 `!GV_<名称>_<Plus|Minus|Set>_"值"` 修改。

```vwso
// “帮忙”
BCH:
    ?JMP_Kind_00
    !GV_Affinity_Plus_"1"
    !LA_KO "도와준다"
```

> **注意** 变量名中不能使用下划线（`_`）。

## 仅在满足条件时显示

```vwso
// “询问秘密”
BCH ?CD_[!GV_Affinity >= "3"] ?JMP_Secret_00 !LA_KO "비밀을 묻는다"
```

运算符为 `== != < > <= >=`，至少一边必须是 `!GV_变量`。字符串和真假值只能用 `==`、`!=`。

## 隐藏对话框

加上 `?LineBackground_False`，显示选项期间对话框会消失。

## 不经选择直接跳转

```vwso
JMP_Night_00
```
