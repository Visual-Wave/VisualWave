# AIアシスタント（MCP）

設定を終えると、プロジェクトに MCP サーバーが登録されます。Claude Code などの MCP 対応ツールを **Unity プロジェクトのフォルダーで**開くと、AI がこのマニュアルを読み、台本をチェックしながら作業します。

> **参考** サーバーに入っているマニュアルとサーバーのメッセージは韓国語です。日本語で依頼してもかまいません。

## 頼み方の例

- 「カフェでハヌルが悩みを打ち明けるシーンを台本にして。」
- 「選択肢で好感度が上がるようにして、3 以上なら秘密の選択肢を出して。」
- 「`?EF_Spin` の演出を作って。」
- 「台本にエラーがないかチェックして。」

## AI が使うツール

| ツール | すること |
| --- | --- |
| `list_manual_topics`, `read_manual`, `search_manual` | このマニュアルを読む |
| `get_syntax` | コマンドの文法とオプション（独自オプションを含む） |
| `list_resources` | 使える背景、キャラクター、表情、位置の番号 |
| `list_scenes` | シーンの一覧 |
| `check_scripts` | 台本のチェック |

## 設定ファイル

プロジェクト直下の `.mcp.json` が、`.visualwave/server/` のサーバーを `dotnet` で実行します。初めて開くときにツールがこのサーバーを信頼するか尋ねたら、許可してください。

パッケージを更新したら、**VisualWave > Install AI Server (MCP)** をもう一度実行します。`.visualwave/` はいつでも作り直せるため、git の対象外です。

他の MCP ツールでは、同じコマンドを自分で登録します。

```powershell
dotnet .visualwave/server/VisualWaveServer.dll --mcp Assets/StreamingAssets/VisualWaveScript
```
