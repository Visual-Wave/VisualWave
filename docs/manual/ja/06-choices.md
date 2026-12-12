# 選択肢と分岐

![2 つの選択肢](img/05-choices.png)

```vwso
// 「これからどこへ行こうか？」
Line_00 ?EF_Typing !LA_KO "이제 어디로 갈까?"
// 「夜のシーンへ行く」
BCH ?JMP_Night_00 !LA_KO "밤 장면으로 간다"
// 「最初からもう一度見る」
BCH ?JMP_Prologue_00 !LA_KO "처음부터 다시 본다"
```

続けて書いた `BCH` は一度に表示されます。`?JMP_` は選んだときに移動するシーンで、なければそのまま次の行へ進みます。

## 変数を変える

変数は先に `.vwsmr` で宣言します。

```vwsmr
#GlobalVariable
Affinity !Type_Int "0"
HasKey !Type_Bool "False"
```

選択肢の中で `!GV_<名前>_<Plus|Minus|Set>_"値"` を使って変えます。

```vwso
// 「手伝う」
BCH:
    ?JMP_Kind_00
    !GV_Affinity_Plus_"1"
    !LA_KO "도와준다"
```

> **注意** 変数名にアンダースコア（`_`）は使えません。

## 条件を満たすときだけ表示する

```vwso
// 「秘密をたずねる」
BCH ?CD_[!GV_Affinity >= "3"] ?JMP_Secret_00 !LA_KO "비밀을 묻는다"
```

演算子は `== != < > <= >=` で、少なくとも一方は `!GV_変数` でなければなりません。文字列と真偽値で使えるのは `==` と `!=` だけです。

## セリフ欄を隠す

`?LineBackground_False` を付けると、選択肢が出ている間はセリフ欄が消えます。

## 選択なしで移動する

```vwso
JMP_Night_00
```
