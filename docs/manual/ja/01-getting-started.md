# はじめに

Visual Wave は、テキストファイルに書いた台本を Unity でビジュアルノベルとして再生するパッケージです。台本はメモ帳でも直せるので、プランナーは物語を、アーティストは絵を、プログラマーは演出コードを分担できます。

![インストール直後の開始シーン](img/01-first-line.png)

> **参考** 開始シーンとそのサンプル台本、このサイトのスクリーンショットは韓国語です。文章は好きな言語に書き換えられます（下の「最初の編集」を参照）。

## 必要なもの

- Unity 6000.0 以上
- AIアシスタント（MCP）を使う場合は .NET 8 以上のランタイム

## インストール

Unity で **Window > Package Manager** を開き、左上の **+** ボタンから **Install package from git URL** を選んで、次のアドレスを貼り付けます。

```text
https://github.com/Visual-Wave/VisualWave.git?path=/package
```

## ワンクリック設定

メニューから **VisualWave > Setup Project** を選びます。少し待つと Console に `[VisualWave] Setup finished` と表示されます。次に `Assets/VisualWaveStarter/VisualWaveStarter.unity` を開いて **Play** を押すと、開始シーンが再生されます。

![Unity エディターで再生した様子](img/editor-play.png)

## 作られるもの

| 場所 | 内容 | 主に編集する人 |
| --- | --- | --- |
| `Assets/StreamingAssets/VisualWaveScript/` | 台本とリソース一覧 | プランナー |
| `Assets/Resources/VisualWave/Starter/` | 絵、音、セリフ欄のプレハブ | アーティスト |
| `Assets/Resources/VisualWave/Handlers/` | 画面を描くハンドラーのプレハブ | プログラマー、アーティスト |
| `Assets/VisualWaveStarter/` | 開始用のハンドラーコードとシーン | プログラマー |
| `.mcp.json`, `.visualwave/` | AIアシスタントの設定 | 触る必要はありません |

> **参考** 設定をもう一度実行しても、すでにあるファイルは上書きしません。編集した内容はそのまま残ります。

## 最初の編集

`Prologue.vwso` を開き、セリフの引用符の中を書き換えて、もう一度 Play を押します。

```vwso
CH_00_00 ?PS_00
// 「こんにちは！ここは Visual Wave の開始シーンだよ。」
Line_00 ?EF_Typing !LA_KO "안녕! 여기는 Visual Wave 시작 장면이야."
```

最初の行はキャラクター 0 を表情 0 で立たせ、最後の行はそのキャラクターのセリフを文字送りで表示します。引用符の中に日本語を書き、`!LA_KO` はそのままでもかまいません。このコードが意味を持つのは、1 行に複数の言語を書くときです（[セリフ](05-dialogue.md)を参照）。ただし開始用のフォントは韓国語用なので、一部の漢字が四角で表示されることがあります（[制限事項](12-limitations.md)を参照）。
