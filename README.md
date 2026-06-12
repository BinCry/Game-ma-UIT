# PROJECT 404 - KÝ ỨC BỊ XÓA

`PROJECT 404 - KÝ ỨC BỊ XÓA` là game horror 3D bối cảnh UIT ban đêm, hiện đang ở trạng thái `playable vertical slice` với hệ menu, pause, settings, save/resume, terminal puzzle, stealth nhẹ và bộ scene blockout có thể chạy trong Unity.

[![Unity](https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![URP](https://img.shields.io/badge/URP-8A2BE2?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/srp/universal-render-pipeline)
[![GitHub Actions](https://img.shields.io/badge/CI%2FCD-2088FF?style=for-the-badge&logo=github-actions&logoColor=white)](https://github.com/features/actions)

## Trạng thái hiện tại
- Gameplay loop chính đã chạy được từ `Bootstrap` sang các chapter scene.
- Có `Main Menu`, `Pause Menu`, `Settings`, `Save/Resume` và flow quay lại chapter gần nhất qua checkpoint.
- Có `scene generator` trong Editor để sinh blockout scene, data definitions, player prefab và các asset nền.
- Có `scene validator` chạy trong Editor/batchmode để rà các scene gameplay chính, bắt lỗi thiếu player, HUD, terminal, portal, objective và các reference cơ bản.
- Đã có build Windows hiện hữu trong `Builds/Windows/Project404.exe`.
- Mức độ chân thực 3D hiện tại vẫn là `blockout + hero props`, chưa phải bản 1:1 hoàn chỉnh toàn bộ campus.

## Thông Tin Kỹ Thuật
- Unity `6.3.11f1`
- Render pipeline: `URP`
- Input: `Input System`
- Navigation: `AI Navigation`
- Cutscene: `Timeline` + `Cinemachine`
- Test: `Unity Test Framework`
- Save format: `JSON`

## Chạy Dự Án
1. Mở project bằng Unity Hub với editor `6000.3.11f1`.
2. Đợi Unity import xong asset/package.
3. Mở scene `Assets/Project404/Scenes/Bootstrap.unity`.
4. Play bằng `Ctrl+P`.

## Điều Khiển
- Di chuyển: `WASD`
- Nhìn: `Mouse`
- Chạy: `Left Shift`
- Cúi: `Ctrl`
- Tương tác: `E`
- Mở terminal điện thoại: `Tab`
- Đèn pin: `F`
- Pause menu: `Esc`

## Menu, Save Và Resume
- `Pause Menu` cho phép tạm dừng và quay lại game.
- `Settings` quản lý volume, mouse sensitivity và subtitles.
- `CheckpointSaveService` lưu JSON ra `persistentDataPath`.
- `GameFlowManager` có thể khởi tạo game mới hoặc resume từ save nếu có file lưu hợp lệ.

## Editor Tools
Trong Unity menu `Project404` hiện có:
- `Project404/Generate Blockout` - sinh scene, prefab, data definitions và build settings.
- `Project404/Generate Model Assets` - sinh asset model blockout trong `Assets/Project404/Art/Models`.
- `Project404/Validate/Gameplay Scenes` - kiểm tra contract của scene gameplay chính.
- `Project404/Validate/Batch Verification` - chạy bộ kiểm tra scene/props/contract tổng hợp không phụ thuộc Unity Test Runner.
- `Project404/Build/Windows x64` - build Windows standalone.

Batchmode tương ứng:
- `Project404.Editor.Project404BootstrapGenerator.GenerateAllBatchmode`
- `Project404.Editor.Project404ModelAssetGenerator.GenerateModelAssetsBatchmode`
- `Project404.Editor.Project404SceneValidator.ValidateGameplayScenesBatchmode`
- `Project404.Editor.Project404BatchVerification.VerifyBatchmode`
- `Project404.Editor.Project404BuildPipeline.BuildWindows64Batchmode`

## Build Windows
- Artifact hiện có: `Builds/Windows/Project404.exe`
- Build target: `Windows x86_64`
- Nên chạy test EditMode trước khi build release.

## Cấu Trúc Thư Mục
- `Assets/Project404/Scenes`
- `Assets/Project404/Scripts`
- `Assets/Project404/Prefabs`
- `Assets/Project404/Art`
- `Assets/Project404/Audio`
- `Assets/Project404/UI`
- `Assets/Project404/Data`
- `Assets/Project404/Materials`
- `Assets/Project404/Lighting`
- `Assets/Project404/Tests`
- `Assets/Project404/ThirdParty`
- `Assets/Project404/References`

## Giới Hạn Hiện Tại
- Khu campus ngoài trời đang ở mức blockout có tỷ lệ và landmark tương đối sát reference, chưa phải model 1:1 hoàn chỉnh.
- Interior chỉ được dựng chi tiết ở các khu truyện chính.
- Nhân vật và props đang ở mức blockout/hero silhouette, chưa phải asset final-quality toàn bộ.
- Cần tiếp tục polish ánh sáng, audio, collision và pacing horror trước khi coi là bản hoàn chỉnh.

## Nguồn Tham Khảo UIT
- UIT 360 tour: https://tuyensinh.uit.edu.vn/uit-tour-360/
- Sơ đồ tổng thể UIT: https://banqlcs.uit.edu.vn/so-do-tong-cac-toa-nha-truong-dai-hoc-cong-nghe-thong-tin
- Tài liệu tham chiếu nội bộ cho blockout 3D nhà A và danh sách phòng
