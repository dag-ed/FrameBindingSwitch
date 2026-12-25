# FrameBindingSwitch 開発ガイド

このリポジトリ全体に適用する。作業前に `git status --short` と対象ファイルを確認し、既存の作業や未追跡の個人設定を保つ。

## 変更先

- アプリは `src/FrameBindingSwitch/`。画面は `UI/`、バインド管理と保存は `Profiles/`、SteamVR 通信と OpenVR 入力は `SteamVR/` に置く。
- 既存の画面は C# の partial class と埋め込み `UI/Theme.xaml` で構成する。共有コンパイル対象は `FrameBindingSwitch.projitems` に定義する。
- 通常のテストは `tests/FrameBindingSwitch.Tests/`、実際の SteamVR を使う検証は `tests/FrameBindingSwitch.VirtualHmd/` に分ける。
- README は概要と最初の操作に絞る。仕様変更に合わせて [操作ガイド](docs/usage.md)、[復旧手順](docs/troubleshooting.md)、[開発手順](docs/development.md) を更新する。

## 維持する動作

- Windows x64、.NET Framework 4.7.1、既存の PowerShell 起動手順を維持する。依存関係の追加や対象環境の変更は理由と影響を説明する。
- `FrameBindingSwitch.exe` と `SteamInput/` の相対位置、アプリキー、アクション ID、既存の設定形式を保つ。
- 元のバインドは編集しない。外部で変更された選択を復元処理で上書きしない。VRChat の自動生成では Skeleton 出力だけを変更し、未割り当ての Grip Touch を保つ。
- テストに実ユーザーのファイル、トークン、個人パスを含めない。製品版に模擬通信やテストドライバーを組み込まない。

## 確認と報告

- C# や入力設定の変更後はルートから `.\build.ps1 -Lab -NoDeploy` を実行する。仮想 HMD 用プログラムはビルドのみで、実行には隔離環境を使う。
- UI 変更時は生成されるプレビューを確認する。配布物の変更時は `.\package.ps1` を実行し、ZIP の内容とリンクを確認する。
- `git diff --check` とステージ内容を確認する。個人設定、実行ログ、生成物をコミットしない。コミットは日本語で簡潔に書く。
- PR には変更前後の動作、テスト結果と未確認事項を書く。模擬テスト、仮想 HMD、物理デバイスの結果は区別する。
- リリースや公開範囲の変更は通常のビルドと分け、依頼がある場合に [公開前チェックリスト](docs/release-checklist.md) を確認する。
