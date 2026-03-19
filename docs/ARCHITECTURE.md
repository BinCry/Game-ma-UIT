# Kiến Trúc PROJECT 404

## Mục Tiêu
Xây một game horror 3D chạy tốt trên PC Windows, có cấu trúc đủ rõ để nhiều agent có thể làm song song mà không dẫm lên nhau.

## Trạng Thái Hiện Tại
- Project đã vượt giai đoạn bootstrap và có `playable vertical slice`.
- `Main Menu`, `Pause Menu`, `Settings`, `Save/Resume` đã được thiết kế trong flow hiện có.
- Có `scene generator` trong Editor để sinh blockout scene, player prefab, data definitions và build settings.
- Có `scene validator` chạy được trong Editor/batchmode để rà scene gameplay chính.
- Có build Windows hiện hữu trong `Builds/Windows/Project404.exe`.

## Kiến Trúc Tổng Quan
- `Bootstrap scene` khởi tạo game flow, save, audio, mental state và terminal service.
- `MainMenu` quản lý start, resume, settings và quit.
- `Gameplay scenes` được load theo chapter, ưu tiên chapter tuyến tính thay vì open-world.
- `ScriptableObject data layer` chứa chapter, objective, puzzle, lore, command, encounter và ending.
- `Runtime services` xử lý state, save, transition, mental health, glitch, enemy, UI và terminal.

## Runtime Services
- `GameFlowManager`: state machine cấp cao cho menu, gameplay, pause, death và ending.
- `SceneTransitionService`: chuyển scene, additive loading, spawn point placement.
- `CheckpointSaveService`: lưu/load JSON, autosave và manual save.
- `ObjectiveTracker`: theo dõi chapter objective và trạng thái tiến trình.
- `PuzzleSystem`: vòng đời puzzle, validate command và reset state.
- `PhoneTerminalSystem`: terminal context, history và command execution.
- `MentalStateSystem`: thanh tâm trí, stress và recovery.
- `GlitchDirector`: hậu kỳ glitch, FOV và camera sway.
- `EnemyDirector`: quản lý fragment AI, chase và stand down.
- `AudioStateController`: mix state cho calm, suspense và chase.
- `LoreArchive`: lưu và restore lore unlock.

## Data Model
- `ChapterDefinition`: id, scene, synopsis, objective chain và checkpoint policy.
- `ObjectiveDefinition`: title, description, auto-activate và progress chain.
- `PuzzleDefinition`: accepted command ids, fail state, mental penalty và success/failure text.
- `TerminalCommandDefinition`: command text, aliases, required objective, target puzzle, lore và ending trigger.
- `EncounterDefinition`: route, trigger, chase và escape.
- `LoreEntryDefinition`: title, body, chapter unlock.
- `EndingConditionDefinition`: điều kiện vào ending, scene kết thúc và objective yêu cầu.

## Save Flow
- Save file dùng JSON để dễ debug và review.
- Lưu tối thiểu:
  - chapter hiện tại
  - checkpoint hiện tại
  - objective states
  - puzzle states
  - unlocked lore
  - mental stability
  - ending path
  - settings
- `GameFlowManager` có thể tạo new game hoặc restore từ save hợp lệ.

## Menu Và Settings
- `Main Menu` là entry point cho new game, resume và quit.
- `Pause Menu` cho phép tạm dừng gameplay mà không phá state.
- `Settings` hiện được thiết kế cho volume, mouse sensitivity và subtitles.
- Các options này nên được lưu cùng save/settings JSON để resume giữ đúng trải nghiệm.

## Scene Strategy
- `Bootstrap`
- `MainMenu`
- `Campus_Exterior`
- `B_Storage`
- `E_Main`
- `E_Floor13`
- `Central_Library`
- `C_Maze`
- `A_ServerRoom`
- `Ending_Good`
- `Ending_Bad`

## Scene Generator
- Menu `Project404/Generate Blockout` sinh:
  - scene gameplay và scene phụ
  - player prefab blockout
  - data definitions cho chapter, objective, puzzle, command, lore, ending
  - build settings scene list
- Generator hiện tạo luôn HUD, terminal panel và các trigger nền để scene có thể chạy được ngay.
- Mục tiêu của generator là giữ repo nhất quán và giúp tái sinh blockout nhanh sau khi đổi data model.

## Scene Validator
- Menu `Project404/Validate/Gameplay Scenes` kiểm tra các scene gameplay chính.
- Validator rà các contract cơ bản:
  - player
  - HUD
  - terminal UI
  - chapter portal / exit trigger
  - objective trigger
  - checkpoint
  - stress/chase setup
  - serialized references quan trọng
- Validator có thể chạy trong batchmode để dùng cho CI hoặc smoke check thủ công.

## 3D Realism Scope
- Exterior campus đang ở mức blockout + landmark gần đúng.
- Interior chỉ dựng chi tiết ở các khu truyện chính.
- Nhân vật, props và facade hiện là `hero blockout`, chưa phải 1:1 final art pass.
- Đây là giới hạn có chủ đích để giữ tốc độ production và tránh scope vỡ.

## Performance Targets
- Mục tiêu runtime: `1080p / 60 FPS`
- Ưu tiên cho máy tầm `GTX 1650` hoặc tương đương
- Dùng bake lighting, occlusion, LOD và additive scene khi cần
- Hạn chế spike khi đổi scene hoặc spawn entity

## Phân Chia Việc Cho Agent
- Một agent xử lý docs và workflow.
- Một agent xử lý runtime gameplay.
- Một agent xử lý scene/art blockout.
- Một agent xử lý tests và CI.
- Không sửa chồng file nếu không cần thiết.

