# Third-party notices / 第三者の権利表示

FrameBindingSwitch is an independent project under the [zlib License](LICENSE). Valve and VRChat do not sponsor or endorse it. External bindings retain their own terms.

FrameBindingSwitch は [zlib ライセンス](LICENSE) の独立したプロジェクトです。Valve や VRChat の公式製品ではありません。外部バインドにはそれぞれの利用条件が適用されます。

## OpenVR

[Valve OpenVR](https://github.com/ValveSoftware/openvr/blob/master/LICENSE) · BSD-3-Clause

The application loads the installed SteamVR runtime. The ZIP contains no OpenVR DLLs or headers. The full notice is in `tests/FrameBindingSwitch.VirtualHmd/OpenVR-LICENSE.txt` in source and `licenses/OpenVR-LICENSE.txt` in the ZIP.

インストール済みの SteamVR を利用し、OpenVR の DLL とヘッダーは同梱しません。許諾文の全文はソースでは `tests/FrameBindingSwitch.VirtualHmd/OpenVR-LICENSE.txt`、ZIP では `licenses/OpenVR-LICENSE.txt` にあります。

## Virtual HMD test tools / 仮想 HMD 検証ツール

[NMS-VRFinePhotoMode](https://github.com/dag-ed/NMS-VRFinePhotoMode/blob/019c0bc8e84c9c848f4d124763fd206140ddbd0d/LICENSE) · Copyright (c) 2026 dag-ed · zlib

Under `tests/FrameBindingSwitch.VirtualHmd/`, `Prepare-VirtualPhoto.ps1` comes from this project and `photo_hands.cpp` is a modified version. Keep `NMS-VRFinePhotoMode-LICENSE.txt` with those sources. These tools are excluded from the application ZIP.

`tests/FrameBindingSwitch.VirtualHmd/` の `Prepare-VirtualPhoto.ps1` は上記プロジェクト由来で、`photo_hands.cpp` はその改変版です。ソース配布時は同じフォルダーの `NMS-VRFinePhotoMode-LICENSE.txt` を保持してください。検証ツールは製品 ZIP の対象外です。
