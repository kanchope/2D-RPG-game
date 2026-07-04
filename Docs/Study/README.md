# 2D RPG 開発学習ノート (Docs/Study)

このディレクトリは、Unity 2D RPG の開発を通じて学んだこと（C#、Unity、デザインパターン、コンピュータサイエンスの基礎）を整理し、将来の自分のための資産にするナレッジベースです。

---

## 📂 フォルダ構成と役割

| フォルダ | 役割 | 主なテーマの例 |
| :--- | :--- | :--- |
| [CS_Basics](./CS_Basics/) | コンピュータサイエンスの基礎 | メモリ管理（GC、スタックとヒープ）、データ構造（キュー、木構造）、最適化 |
| [DesignPatterns](./DesignPatterns/) | 設計パターン（デザインパターン） | ステートパターン、シングルトンパターン、オブザーバーパターン |
| [Unity_CSharp](./Unity_CSharp/) | C# & Unity の機能・言語仕様 | デリゲートとイベント、コルーチン、インターフェース、新しいInput System |
| [Troubleshooting](./Troubleshooting/) | エラーや想定外の挙動の解決記録 | バグの原因分析、Unity特有の罠、修正プロセス |
| [Templates](./Templates/) | 新しいノートを書くためのひな形 | 記事作成用のテンプレート |

---

## 📝 テンプレート

新しい記事を書くときは、以下のテンプレートをコピーして使います。

* [技術学習ノートのテンプレート](./Templates/Template_TechNote.md)
* [トラブルシューティングのテンプレート](./Templates/Template_Trouble.md)

---

## 🚀 学習ログ・記事一覧

現在作成済みのドキュメントです。

### 🎨 デザインパターン
* [ステートパターン (State Pattern) によるプレイヤー制御](./DesignPatterns/StatePattern.md) (最初のサンプル)

---

## 💡 AI（Antigravity）へのドキュメント作成依頼のコツ

自分でゼロからドキュメントを書くのが面倒なときは、AIに下書きを書かせてレビューするのが最も効率的です。

**チャットでの依頼例:**
> 「今実装した〇〇機能について、`Docs/Study/Templates/Template_TechNote.md` のフォーマットに従って `Docs/Study/カテゴリ/ファイル名.md` に学習ノートを作って。」
