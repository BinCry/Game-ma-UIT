# AGENTS.md

Tài liệu này dành cho mọi agent làm việc trong repo `PROJECT 404 - KÝ ỨC BỊ XÓA`.

## Nguyên tắc chung
- Đọc `README.md`, `docs/ARCHITECTURE.md` và `docs/GAME_DESIGN.md` trước khi sửa.
- Chỉ sửa đúng phạm vi task.
- Không revert thay đổi của người khác nếu không được yêu cầu rõ.
- Không dùng lệnh git phá hủy.
- Luôn giữ file `.meta` đồng bộ với asset Unity.

## Ownership và phối hợp
- Ưu tiên chia việc theo subsystem: docs, scene, gameplay, UI, audio, CI, tests.
- Nếu thấy file đã có người khác chỉnh, không tự ý rewrite cả file trừ khi thật cần.
- Khi phải chạm vào cùng scene hoặc prefab, ghi rõ phần mình sửa và tránh đè layout của người khác.

## Chuẩn sửa đổi
- Dùng `apply_patch` khi cần chỉnh file bằng tay.
- Giữ code và docs ở dạng dễ review, tránh thay đổi lan rộng không cần thiết.
- Mỗi thay đổi logic phải đi kèm giải thích ngắn trong docs hoặc comment ngắn gọn khi thật sự cần.
- Không thêm package mới nếu package hiện tại đã đủ.

## Commit rule
- Branch name:
  - `feature/<short-name>`
  - `fix/<short-name>`
  - `docs/<short-name>`
  - `chore/<short-name>`
- Commit message theo `Conventional Commits`
- Ví dụ:
  - `docs: add project architecture`
  - `feat: add save checkpoint model`
  - `fix: prevent terminal softlock`

## Checklist trước khi xong
- Build hoặc test tối thiểu phần liên quan.
- Kiểm tra console Unity không có lỗi mới.
- Giữ repo sạch với `.meta` và cấu trúc thư mục ổn định.
- Nếu đổi interface, cập nhật README hoặc docs liên quan.

## Output mong đợi từ agent
- Báo rõ file đã sửa
- Báo rõ assumptions nếu có
- Báo test đã chạy và kết quả
- Không viết dài lan man khi chỉ cần nêu phần quan trọng
