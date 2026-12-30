# 開発とテスト

[English](en/development.md)

[README](../README.md) ・ [開発時の規約](../AGENTS.md) ・ [公開前確認](release-checklist.md) ・ [ライセンス](licensing.md)

## 開発環境

Windows x64 で Visual Studio 2022 または Build Tools の .NET デスクトップ開発ツールと .NET Framework 4.7.1 ターゲットパックを使用します。追加の NuGet パッケージは不要です。通常のビルドと模擬テストには SteamVR や HMD は不要です。

Visual Studio では [FrameBindingSwitch.sln](../FrameBindingSwitch.sln) を開き、起動プロジェクトを FrameBindingSwitch、プラットフォームを x64 にします。通常のビルド出力は各プロジェクトの `bin/x64/Debug/` または `bin/x64/Release/` です。

## コマンド

リポジトリのルートで PowerShell を使います。スクリプトの既定は Release です。

| コマンド | 動作 |
|---|---|
| `.\build.ps1` | 本体と自動テストをビルドし、テスト成功後にルートの EXE を更新 |
| `.\build.ps1 -Lab -NoDeploy` | 仮想 HMD 用プロジェクトもビルド。ルートの EXE は更新しない |
| `.\build.ps1 -Configuration Debug -NoDeploy` | Debug でビルドと自動テスト |
| `.\package.ps1` | Release のビルドとテスト後、`dist/FrameBindingSwitch-win-x64.zip` を作成し、各ファイルを SHA-256 で照合 |

通常版が動作中の開発には `-NoDeploy` を使います。自動起動をルートの EXE に設定している場合は、終了後に `.\build.ps1` で更新します。製品 EXE からテスト処理を分離したため、個別のテストは `.\TestRunner.exe --test tests\FrameBindingSwitch.Tests\Fixtures\synthetic-with-pose.json` のように実行します。

## 構成

| ディレクトリ | 役割 |
|---|---|
| [src/FrameBindingSwitch](../src/FrameBindingSwitch) | WPF 本体。Program.cs がエントリーポイント |
| [UI](../src/FrameBindingSwitch/UI) | ウィンドウ、編集、設定、プレビュー、埋め込みテーマ |
| [Profiles](../src/FrameBindingSwitch/Profiles) | プロファイルの検出・保存・復元、Skeleton 操作 |
| [SteamVR](../src/FrameBindingSwitch/SteamVR) | ローカル API と OpenVR の入力・振動 |
| [SteamInput](../SteamInput) | ランタイムのマニフェストと初期バインド。自動起動との互換性のためルートに配置 |
| [tests/FrameBindingSwitch.Tests](../tests/FrameBindingSwitch.Tests) | 一時フォルダーと2種類の自作テスト JSON を使う模擬テスト |
| [tests/FrameBindingSwitch.VirtualHmd](../tests/FrameBindingSwitch.VirtualHmd) | 仮想 HMD の検証ランナー、ドライバー、検証用データ |
| [tests/Shared](../tests/Shared) | 両テスト用の UI 操作と待機処理 |
| [mockup](mockup) | 設計時の HTML と画面例。現行の WPF 画面例は [images](images) に保存 |

現在のテストは partial class の非公開メンバーを使用します。3プロジェクトは [FrameBindingSwitch.projitems](../src/FrameBindingSwitch/FrameBindingSwitch.projitems) で製品ソースを共有し、テスト用の模擬通信は `TEST_RUNNER` が定義された自動テストにだけ含めます。新しいソースディレクトリを追加するときは共有項目も更新してください。

## 検証範囲

- 自動テストはバインドの復元、プロファイル編集、タイムアウト、表示サイズに加え、自動起動時の非表示、初回のクイックパネル、再表示と再格納を確認します。`--preview` で生成するルートの PNG はサンプルです。内容を確認してから必要な画面だけを `docs/images/` に反映します。
- 仮想 HMD 用の EXE は通常環境で起動しないでください。[準備メモ](testing/RESULTS.md) の隔離環境で vrserver の PID と `chord` または `desktop` を指定します。[過去の回帰テスト](testing/Regression.md) は実施当時の結果です。
- 実際の振動の強さ、ゲーム内の反映、操作の干渉は実機で確認します。

## コントローラー検証

機種の自動判定には OpenVR の左右の役割とコントローラー種別を使用します。模擬テストでは機種変更時の復元、異機種の拒否、Skeleton なしの既存バインドを確認します。実機では自動判定、同時押し、振動、ゲーム内の反映を機種ごとに確認してください。

## 多言語対応

`UI/Strings-en.xaml` と `UI/Strings-ja.xaml` のキーと書式引数を揃えます。WPF リソース辞書は EXE に埋め込みます。アプリの文言には `T(key)` を使い、ユーザーの入力内容は翻訳しません。自動テストで日英の画面と表示言語の自動選択を確認します。

## バージョン管理

[セマンティックバージョニング](https://semver.org/lang/ja/) を採用し、0.1.0 から開始します。0.x では互換性を保つ修正はパッチ、機能追加や破壊的変更はマイナーを上げます。保存済みプロファイル、バインド ID、起動コマンドに移行が必要な場合は手順を明記します。互換性を保証する範囲が固まった時点で 1.0.0 とします。

[AssemblyInfo.cs](../src/FrameBindingSwitch/AssemblyInfo.cs) の `Core` を更新します。EXE の製品バージョンは `X.Y.Z`、Windows ファイルとアセンブリのバージョンは `X.Y.Z.0` です。タグは `vX.Y.Z` とし、パッケージ作成時に EXE と照合します。Actions の ZIP 名は固定し、リリース配布時は `FrameBindingSwitch-vX.Y.Z-win-x64.zip` とします。

隔離した仮想 HMD で Index を試すには、SteamVR と Lab の起動前にテスト用プロセスだけで `FBS_TEST_INDEX=1` を設定します。ドライバーは両手を knuckles として登録し、手の入力ファイルの第14列を 0（離す）、1（押す）、2（触れる）として読みます。`chord` 試験では VRChat キーに対し、Skeleton 無効で Global、Action Menu、One Hand の左右に Gesture Trigger Axis がある合成 base.json を選択し、別の external.json を用意します。元の SteamVR 設定や実ユーザーのバインドは使用しません。

## 配布物の作成

初回は `.\scripts\get-inno.ps1` で指定バージョンの [Inno Setup](https://jrsoftware.org/inno-setup/downloads) をビルド専用フォルダーに取得し、SHA-256 を検証します。既存の ISCC.exe は `-Compiler` で指定できます。`.\package.ps1` はポータブル ZIP と、検証済み ZIP の内容を使った `dist/FrameBindingSwitch-Setup-win-x64.exe` を作成します。`-PortableOnly` なら Inno Setup なしでオフラインで ZIP のみ作成できます。

セットアップは現在のユーザー向けです。任意の自動起動登録では SteamVR 停止中に appconfig.json の manifest_paths と対象の vrappconfig の autolaunch を更新します。置き換えたファイルには .FrameBindingSwitch.bak のバックアップが残ります。アプリ内の設定変更は OpenVR を使います。インストーラー試験は GitHub ホストの初期状態の Windows で模擬 SteamVR 設定を使用します。

## GitHub Actions

[Windows build](../.github/workflows/build.yml) は手動または `v` で始まるタグの push で実行します。成功した ZIP と Setup EXE は Artifacts に14日間保存します。リリース作成と公開範囲の変更は自動化していません。
