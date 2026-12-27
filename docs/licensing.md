# ライセンスと再配布の確認

[English](en/licensing.md) ・ [公開前確認](release-checklist.md) ・ [第三者の権利表示](../THIRD_PARTY_NOTICES.md)

## 本体と製品 ZIP

本体と本プロジェクト独自の設定には [zlib ライセンス](../LICENSE) を適用します。商用利用、改変、再配布が可能です。出所を偽らず、改変したソースはその旨を明記し、ソース配布時は許諾文を変更せずに残してください。[ライセンス原文](https://opensource.org/license/zlib)

- [配布スクリプト](../package.ps1) にある JSON は [アクション定義](../SteamInput/actions.json) と独自の初期バインド（[Frame](../SteamInput/frame.json)・[Index](../SteamInput/index.json)）です。[マニフェスト](../SteamInput/frameswitch.vrmanifest) とともに本アプリ用で、View ＋ Menu、左右トラックパッドの同時押しと振動を定義します。VRChat の標準バインドや Workshop の作品は同梱しません。
- VRChat 用プリセットは利用者のバインドからローカルで生成します。そのコピーや外部から取得した JSON を配布する場合は、元の作者や配布元の条件を別途確認してください。
- [OpenVR の許諾文](https://github.com/ValveSoftware/openvr/blob/master/LICENSE) を ZIP に収録します。OpenVR のソースやバイナリを再配布する場合、著作権表示、条件、免責条項を保持し、Valve 等の名前を無断で推薦・宣伝に使わないでください。

## ソースと履歴

- 現行の [自動テスト](../tests/FrameBindingSwitch.Tests/Fixtures) は自作の最小データです。[仮想 HMD](../tests/FrameBindingSwitch.VirtualHmd) の sample.json、sample-binding.json、sample.vrmanifest は検証アプリ専用です。ドライバーの改変を明記し、元のライセンスを保存しています。いずれも製品 ZIP には入りません。
- **公開前に要対応**。旧 Frame-Quest.json と Frame-Quest-NoPose.json では、アクションセットごとに sources の各要素をキー順を無視して比較すると、インストール済み VRChat の bindings_oculus_touch.json と各14件が一致しました。一致だけで複製とは断定できませんが、旧ファイルの出所と再配布許可は未確認です。[VRChat 利用規約](https://hello.vrchat.com/legal) と [Steam 利用規約の第6条](https://store.steampowered.com/subscriber_agreement/) からも、この2件を GitHub で再配布できる根拠は確認できませんでした。
- ファイルを削除しても過去のコミットに残ります。許可を確認するか、確認済みのツリーだけを履歴なしで新しい公開リポジトリに取り込み、旧履歴は非公開で保管してください。公開先が変わる場合は README と文書の GitHub リンクも更新します。
