# Kiến Trúc PROJECT 404

## Mục tiêu
Xây một game horror 3D chạy tốt trên PC Windows, dùng Unity 6.3.11f1 và URP, có cấu trúc đủ rõ để một dev chính và nhiều agent phụ có thể làm song song mà không đạp nhau.

## Kiến trúc tổng quan
- `Bootstrap scene` khởi tạo config, audio, save, input và game flow.
- `MainMenu` quản lý start/load/settings/quit.
- `Gameplay scenes` được load additive theo chapter.
- `ScriptableObject data layer` giữ chapter, objective, puzzle, lore, encounter và ending.
- `Runtime services` quản lý state, save, transition, mental health, glitch, enemy và UI.

## Runtime services
- `GameFlowManager`: state machine cấp cao cho menu, gameplay, pause, death, ending.
- `SceneTransitionService`: chuyển scene, additive loading, fade và spawn point.
- `CheckpointSaveService`: lưu/chặn load state, autosave và manual save.
- `ObjectiveTracker`: theo dõi mission, reveal và tiến trình chapter.
- `PuzzleSystem`: vòng đời puzzle, input, success/fail và reset.
- `PhoneTerminalSystem`: terminal gameplay, command input và decode interface.
- `MentalStateSystem`: trạng thái sức mạnh tâm trí, hiệu ứng glitch và hồi phục.
- `GlitchDirector`: điều khiển post-processing, screen distortion và audio cue.
- `EnemyDirector`: spawn, patrol, investigate, chase và despawn.
- `AudioStateController`: ambience, stinger, chase layer và transition mix.
- `LoreArchive`: lưu các mảnh lore đã mở.

## Data model
- `ChapterDefinition`: mô tả chapter, scene, objective chain và checkpoint policy.
- `ObjectiveDefinition`: task, condition, reward và next step.
- `PuzzleDefinition`: input, validation, fail state, hint và reset rule.
- `TerminalCommandDefinition`: lệnh hợp lệ, output và effect.
- `EncounterDefinition`: patrol route, trigger, chase, escape.
- `LoreEntryDefinition`: title, body, unlock condition.
- `EndingConditionDefinition`: điều kiện vào ending tốt/xấu.

## Save flow
- Save file dùng JSON để dễ debug và review.
- Lưu tối thiểu:
  - chapter hiện tại
  - objective flags
  - puzzle flags
  - unlocked lore
  - mental state seed
  - ending path
  - settings
- Autosave xảy ra sau chapter beat quan trọng và trước chase/finale.

## Scene strategy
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

## Map design
- Dựng exterior campus gần 1:1 theo reference official.
- Interior full chỉ cho các khối truyện chính.
- Phần phụ được khóa hoặc set dressing để giữ nhịp horror và tiết kiệm scope.

## Performance targets
- Target runtime: `1080p / 60 FPS`
- Tối ưu cho `GTX 1650` hoặc tương đương
- Dùng bake lighting, occlusion, LOD và additive scene khi cần
- Hạn chế spike khi chuyển scene hoặc spawn entity

## Phân chia việc cho agent
- Một agent xử lý docs và workflow.
- Một agent xử lý gameplay runtime.
- Một agent xử lý scene/art blockout.
- Không sửa chồng file nếu không cần.

