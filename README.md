# PROJECT 404 - KÝ ỨC BỊ XÓA

`PROJECT 404 - KÝ ỨC BỊ XÓA` là game horror 3D bối cảnh UIT về một sinh viên năm cuối vô tình kích hoạt `Soul_Link.exe` và bị kéo vào vùng nhiễu thực tại. Game nhấn mạnh không khí ban đêm, hành lang dài, ghi nhớ bị xóa, puzzle terminal, stealth và áp lực tâm lý.

## Tóm tắt nhanh
- Thể loại: `single-player horror`, `FPS hybrid`
- Nền tảng mục tiêu: `PC Windows`
- Engine: `Unity 6.3.11f1`
- Render pipeline: `URP 17.3`
- Trụ gameplay: `puzzle + stealth`
- Kết cấu truyện: `linear chapters`
- Ending: `2 ending`

## Stack kỹ thuật
- Unity `6.3.11f1`
- `Universal Render Pipeline 17.3`
- `Input System`
- `AI Navigation`
- `Timeline`
- `Cinemachine`
- `Unity Test Framework`
- `AudioMixer` mặc định của Unity
- `ScriptableObject` cho dữ liệu chapter, puzzle, encounter, lore, ending
- Save format: `JSON`

## Chạy dự án
1. Mở project bằng `Unity Hub` với editor `6000.3.11f1`.
2. Chờ Unity import asset và package.
3. Mở scene bootstrap hoặc scene đang active trong `Assets/Scenes/`.
4. Play bằng `Ctrl+P`.

## Điều khiển mặc định
- Di chuyển: `WASD`
- Nhìn: `Mouse`
- Chạy: `Left Shift`
- Cúi: `Ctrl`
- Tương tác: `E`
- Mở terminal điện thoại: `Tab`
- Đèn pin: `F`
- Menu pause: `Esc`

## Cấu trúc thư mục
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

## Quy tắc làm việc
- Không sửa scene, prefab hoặc script ngoài phạm vi task nếu chưa cần.
- Luôn giữ `.meta` đi kèm khi thêm hoặc đổi asset.
- Không commit thẳng lên `main`.
- Không dùng lệnh git phá hủy như `reset --hard` hoặc `checkout --`.
- Mỗi thay đổi gameplay nên có ảnh, video hoặc test evidence.
- Tài nguyên tải từ internet chỉ dùng làm reference để dựng lại, không dùng trực tiếp nếu chưa rõ license.

## Branch và commit
- Branch: `feature/...`, `fix/...`, `docs/...`, `chore/...`
- Commit: `Conventional Commits`
- Ví dụ: `feat: add terminal puzzle state machine`
- PR phải mô tả rõ scope, rủi ro, test, và ảnh chụp hoặc video nếu thay đổi gameplay

## Agent workflow
- Luôn đọc `AGENTS.md` và `docs/ARCHITECTURE.md` trước khi sửa code.
- Tách thay đổi theo subsystem, tránh edit chồng lên cùng scene/prefab nếu không cần.
- Nếu cần chỉnh cùng file với người khác, ưu tiên trao đổi trước và chia phần rõ ràng.
- Khi xong một nhánh, cập nhật docs nếu interface, flow hoặc data model thay đổi.

## Build Windows
- Mục tiêu build: `Windows x86_64`
- Chạy các test `EditMode` và `PlayMode` trước khi build release
- Build artifact nên đặt theo version hoặc branch để dễ truy vết
- Chạy batch build: `Unity.exe -batchmode -nographics -projectPath "<path>" -executeMethod Project404.Editor.Project404BuildPipeline.BuildWindows64Batchmode`

## Internet references
- UIT 360 tour: <https://tuyensinh.uit.edu.vn/uit-tour-360/>
- Sơ đồ tổng thể UIT: <https://banqlcs.uit.edu.vn/so-do-tong-cac-toa-nha-truong-dai-hoc-cong-nghe-thong-tin>
- Danh sách phòng: Google Sheet chính thức của Ban quản lý cơ sở
- Tài liệu GIS 3D nhà A: tài liệu tham chiếu nội bộ/official đang dùng để dựng blockout

## Tình trạng hiện tại
- Repo đang ở giai đoạn bootstrap tài liệu và khung kỹ thuật.
- Gameplay, scene, AI và map sẽ được triển khai theo phase để bảo đảm ổn định.
