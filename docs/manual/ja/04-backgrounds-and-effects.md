# 背景、CG、演出、音

![昼の背景](img/04-question.png)
![夜の背景](img/07-night.png)

## 背景

```vwso
BG_01              // なめらかに重ねて切り替え
BG_01 ?EF_Cut      // すぐに切り替え
BG_01 ?EF_Shiver   // 画面を揺らす
```

背景の絵は 1920 x 1080 を推奨します。`.vwsor` の `#BG` に番号とパスを書きます。

```vwsor
#BG
02 VisualWave/Game/Cafe.png 카페
```

## CG

```vwso
CG_00 ?EF_OnlyCG
```

画面いっぱいに絵を表示し、次の `BG_` で消えます。`?EF_OnlyCG` を付けると、キャラクターとセリフ欄も片付けます。このオプションは CG 番号のすぐ後に書く必要があります。

## 場面転換

開始用プロジェクトには、黒い画面と白い画面から切り替わる演出があります。

![黒い画面から夜のシーンが現れる途中](img/06-fade-to-night.png)

```vwso
CustomEF_00        // 黒い画面から
CustomEF_01        // 白い画面から
```

`#CUSTOMEF` にプレハブを追加登録すると、画面を覆ってから徐々に消します。

## 音

```vwso
BGM_00             // BGM を差し替え（前の曲が小さくなってから次の曲）
SFX_00             // 効果音を 1 回
```

```vwsor
#BGM
00 VisualWave/Game/Theme.ogg 주제곡
#SFX
01 VisualWave/Game/Door.wav 문 여는 소리
```

## 開始用ハンドラーがしないこと

`PPEF_`、`CameraEF_`、`PostProcess` は Console に知らせるだけで、`BCHBG_`（選択肢ウィンドウの変更）は処理しません。必要なゲームではハンドラーを作って入れてください。
