# トラブルシューティング

[English](en/troubleshooting.md)

[ホーム](../README.md) ・ [操作と設定ファイル](usage.md)

## 自動起動時に黒いウィンドウが残る

通知領域のアイコンをダブルクリックしてメイン画面を開き、「元に戻して終了」で閉じます。SteamVR を終了して v0.3.1 以降へ更新してください。更新後も再発する場合は、SteamVR が旧版を起動していないか確認します。

## SteamVR と同時に起動しない

自動起動時は画面が開かないため通知領域を確認します。セットアップで登録できなかった場合は SteamVR を起動し、インストール先の `enable-startup.cmd` を実行します。古い登録先や空白・日本語を含むパスでは起動に失敗する場合があります。Steam の `logs/vrserver.txt` で `local.frameswitch` と `LaunchFailed` を確認してください。セットアップや削除を再試行する前に SteamVR を終了します。登録解除に失敗したら削除をキャンセルし、SteamVR 終了後に再試行してください。

## 元のバインドに戻したい

1. ホームで対象アプリを確認し、「元のバインドに戻す」を押します。初期設定では SteamVR の終了通知を受けたときにも復元します。
2. 強制終了や通信切断の後は、SteamVR と FrameBindingSwitch を再起動して同じ操作を試します。
3. 復元先が見つからない場合は SteamVR で元のバインドを直接選択し、ホームの更新ボタンで確認します。復旧が終わるまで保存先のファイルは残してください。

## ボタンで反応しない

- ホームで対象アプリと接続状態を確認します。SteamVR の標準インストール先は `C:\Program Files (x86)\Steam\steamapps\common\SteamVR` です。
- Ctrl＋Alt＋F9 で切り替わる場合は「入力設定」の受付状態と、SteamVR の FrameBindingSwitch バインドを確認します。ホームの機種が合っているか確認してください。Frame は左 View ＋ 右 Menu、Index は左右トラックパッドの同時押しが初期割り当てです。Index のカスタム設定では「同時押し（左）」「同時押し（右）」の両方を設定するか、「次のプロファイル」を直接割り当ててください。ほかの機種は SteamVR で割り当ててください。
- 振動だけ出ない場合はアプリの振動設定と両手への出力割り当てを確認します。
- 入力だけを調べるには通常版を終了し、`Setup-FrameBindingSwitch.cmd` を実行します。Esc で終了します。

## 長い振動が1回鳴った

ホームのエラー表示を確認します。登録先の JSON が存在するか、対象アプリとコントローラーが一致するか、Workshop に接続できるかを確認してください。自動生成には元のバインドの Skeleton 設定も必要です。

## VRChat で指が動かない

ホームは SteamVR が選択したバインドを示します。VRChat の Avatars Use Finger Tracking と、アバターの Tracking Control による指の制御も確認してください。

## 起動や接続ができない

展開先に `SteamInput` があるか確認します。移動後は SteamVR 起動中に `enable-startup.cmd` で再登録します。FrameBindingSwitch は SteamVR の非公開ローカル API に依存するため、SteamVR の更新で動作が変わることがあります。

[不具合報告](https://github.com/dag-ed/FrameBindingSwitch/issues/new/choose)には再現手順と各バージョンを添え、ログや画像のユーザー名、個人フォルダー、アカウント ID を伏せてください。
