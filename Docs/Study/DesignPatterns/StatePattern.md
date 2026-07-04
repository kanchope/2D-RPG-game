# ステートパターン (State Pattern) によるキャラクター状態管理

## 📌 概要・何のために使うのか？
アクションゲームやRPGのキャラクターは、状況に応じて「待機（Idle）」「移動（Move）」「ジャンプ（Jump）」「ダッシュ（Dash）」など、様々な**状態（State）**に変化します。

これらを愚直に一つのスクリプトで管理しようとすると、以下のような問題が発生します。
* `Update` メソッドの中に `if (isGrounded && isDashing) { ... }` のような巨大な条件分岐が作られ、コードがスパゲッティ化する。
* 新しいアクション（例: 「壁ジャンプ」など）を追加するたびに、既存の複雑な分岐コードを書き直す必要があり、バグを埋め込みやすい。

**ステートパターン**は、これらの各状態を個別の「クラス」として独立させ、状態ごとの振る舞いをカプセル化することで、コードの保守性と拡張性を劇的に向上させる設計パターンです。

---

## ⚙️ 仕組み・コンセプト

### 1. コンピュータサイエンスの基礎：有限オートマトン (FSM)
ステートパターンは、CS（計算機科学）で学ぶ**有限オートマトン（Finite State Machine: FSM）**という数学的モデルを、オブジェクト指向プログラミング（OOP）で表現したものです。

* **有限個の状態**: キャラクターは同時に1つの状態しか取らない（例: 待機中 かつ ダッシュ中 にはなれない）。
* **状態遷移（Transition）**: 特定の入力やイベント（例: ジャンプボタンが押される）によって、ある状態から別の状態へ切り替わる。

### 2. オブジェクト指向の原則：ポリモーフィズム（多態性）
状態そのものを「オブジェクト」として扱います。メインの処理（`Player`）は「現在どの状態か」を意識せず、単に「現在の状態オブジェクトの `Update()` を実行する」という処理を行います。これにより、実行時に自動的に適切な状態（具象クラス）の処理が呼び出されます。

---

## 💻 このプロジェクトでの具体的な実装例

このプロジェクトでは、以下の3つの要素でステートマシンが構築されています。

1. **[StateMachine.cs](../../../Assets/Scripts/StateMachine.cs)**: 状態の切り替えと現在状態の保持を担当します。
2. **[EntityState.cs](../../../Assets/Scripts/EntityState.cs)**: すべての状態の基底となる抽象クラス。Enter（開始時）、Update（毎フレーム）、Exit（終了時）のライフサイクルを持ちます。
3. **具体的な状態クラス（例: `Player_IdleState`, `Player_DashState`）**: `EntityState` を継承し、それぞれの状態における固有のアニメーションや動きを定義します。

### 主要コード解説

#### ① 状態を管理するコントローラー: `StateMachine`
`ChangeState` が呼ばれると、古い状態の `Exit()` を呼び出して後処理をし、状態変数を入れ替えてから、新しい状態の `Enter()` を呼び出します。

```csharp
public class StateMachine
{
    public EntityState currentState { get; private set; }

    public void Initialize(EntityState startState)
    {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        currentState.Exit();       // 前の状態の後処理
        currentState = newState;   // 状態の切り替え
        currentState.Enter();      // 新しい状態の開始処理
    }

    public void UpdateActiveState()
    {
        currentState.Update();     // 現在の状態の毎フレーム処理を実行
    }
}
```

#### ② 状態の共通定義: `EntityState` (抽象クラス)
すべての状態に共通する変数（プレイヤーへの参照、StateMachineへの参照、再生するアニメーション名など）と、ライフサイクルメソッドを定義しています。

```csharp
public abstract class EntityState
{
    protected Player player;
    protected StateMachine stateMachine;
    protected string animBoolName;

    // コンストラクタで共通の参照をキャッシュする
    public EntityState(Player player, StateMachine stateMachine, string animBoolName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        anim.SetBool(animBoolName, true); // アニメーション開始
        triggerCalled = false;
    }

    public virtual void Update() 
    {
        stateTimer -= Time.deltaTime;
        // どの状態からでもダッシュボタンが押されたらダッシュ状態に遷移する共通処理
        if (input.Player.Dash.WasPressedThisFrame() && CanDash())
        {
            stateMachine.ChangeState(player.dashState);
        }
    }

    public virtual void Exit()
    {
        anim.SetBool(animBoolName, false); // アニメーション終了
    }
}
```

---

## 💡 学んだこと・注意点

### メリット (OOP設計原則との結びつき)
* **単一責任の原則 (SRP)**: 「待機中の処理は `Player_IdleState`」「ダッシュ中の処理は `Player_DashState`」のように、各クラスが1つの状態のルールだけに責任を持ちます。
* **開放閉鎖の原則 (OCP)**: 新しい状態（例: 壁登りなど）を追加したい時、既存の `Player.cs` や他のStateクラスを変更することなく、新しいクラスを作るだけで機能追加ができます（拡張に対して開いており、修正に対して閉じている）。

### 注意点・デメリット
* **クラス数の増加**: 状態が増えるたびにファイル（クラス）が増えるため、プロジェクトのファイル構成を整理しておく必要があります。
* **状態間のデータ共有**: 状態クラスがプレイヤーのデータにアクセスできるように、コンストラクタで `Player` の参照を渡して保持しておく設計が必要になります。
