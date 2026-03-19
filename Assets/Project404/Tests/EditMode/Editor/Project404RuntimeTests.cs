using System;
using System.Reflection;
using NUnit.Framework;
using Project404.Runtime.Core;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Tests.EditMode
{
    public sealed class Project404RuntimeTests
    {
        [Test]
        public void SaveFileSerializer_RoundTrip_PreservesRuntimeFields()
        {
            var original = new SaveGameData
            {
                currentChapterId = "chapter.e_main",
                currentCheckpointId = "checkpoint.foyer",
                currentEndingId = "ending.delete",
                mentalStability = 42.5f,
                mentalSeed = 404,
                savedAtUtc = "2026-03-18T00:00:00.0000000Z"
            };

            original.objectiveStates.Add(new SaveGameData.StateEntry("obj.findSoulLink", (int)ObjectiveProgressState.Active));
            original.puzzleStates.Add(new SaveGameData.StateEntry("puzzle.soul_link", (int)PuzzleProgressState.Solved));
            original.unlockedLoreIds.Add("lore.2012");
            original.settings.masterVolume = 0.65f;
            original.settings.musicVolume = 0.55f;
            original.settings.sfxVolume = 0.9f;
            original.settings.mouseSensitivity = 1.3f;
            original.settings.subtitlesEnabled = false;

            var json = SaveFileSerializer.Serialize(original);
            var restored = SaveFileSerializer.Deserialize(json);

            Assert.That(restored.currentChapterId, Is.EqualTo("chapter.e_main"));
            Assert.That(restored.currentCheckpointId, Is.EqualTo("checkpoint.foyer"));
            Assert.That(restored.currentEndingId, Is.EqualTo("ending.delete"));
            Assert.That(restored.mentalStability, Is.EqualTo(42.5f).Within(0.0001f));
            Assert.That(restored.mentalSeed, Is.EqualTo(404));
            Assert.That(restored.objectiveStates, Has.Count.EqualTo(1));
            Assert.That(restored.objectiveStates[0].id, Is.EqualTo("obj.findSoulLink"));
            Assert.That(restored.objectiveStates[0].value, Is.EqualTo((int)ObjectiveProgressState.Active));
            Assert.That(restored.puzzleStates[0].value, Is.EqualTo((int)PuzzleProgressState.Solved));
            Assert.That(restored.unlockedLoreIds, Has.Count.EqualTo(1));
            Assert.That(restored.settings.masterVolume, Is.EqualTo(0.65f).Within(0.0001f));
            Assert.That(restored.settings.musicVolume, Is.EqualTo(0.55f).Within(0.0001f));
            Assert.That(restored.settings.sfxVolume, Is.EqualTo(0.9f).Within(0.0001f));
            Assert.That(restored.settings.mouseSensitivity, Is.EqualTo(1.3f).Within(0.0001f));
            Assert.That(restored.settings.subtitlesEnabled, Is.False);
            Assert.That(restored.savedAtUtc, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void ObjectiveTracker_BeginsAndCompletesChapterObjective()
        {
            var objective = CreateAsset<ObjectiveDefinition>(definition =>
            {
                SetField(definition, "definitionId", "obj.findSoulLink");
                SetField(definition, "title", "Find Soul_Link.exe");
                SetField(definition, "description", "Recover the corrupted executable.");
                SetField(definition, "autoActivate", true);
            });

            var chapter = CreateAsset<ChapterDefinition>(definition =>
            {
                SetField(definition, "definitionId", "chapter.b_storage");
                SetField(definition, "chapterName", "Kho toa B");
                SetField(definition, "synopsis", "Search the storage room.");
                SetField(definition, "sceneName", "B_Storage");
                SetField(definition, "nextChapterId", "chapter.e_main");
                SetField(definition, "objectives", new[] { objective });
            });

            var trackerObject = new GameObject("ObjectiveTracker");
            var tracker = trackerObject.AddComponent<ObjectiveTracker>();

            tracker.BeginChapter(chapter, true);

            Assert.That(tracker.CurrentChapterId, Is.EqualTo("chapter.b_storage"));
            Assert.That(tracker.IsObjectiveActive("obj.findSoulLink"), Is.True);

            tracker.CompleteObjective("obj.findSoulLink");

            Assert.That(tracker.IsObjectiveCompleted("obj.findSoulLink"), Is.True);
            Assert.That(tracker.GetState("obj.findSoulLink"), Is.EqualTo(ObjectiveProgressState.Completed));

            Cleanup(trackerObject, chapter, objective);
        }

        [Test]
        public void GameDatabase_ReturnsRegisteredRuntimeDefinitions()
        {
            var chapter = CreateAsset<ChapterDefinition>(definition =>
            {
                SetField(definition, "definitionId", "chapter.e_main");
                SetField(definition, "chapterName", "Toa E");
                SetField(definition, "sceneName", "E_Main");
            });

            var command = CreateAsset<TerminalCommandDefinition>(definition =>
            {
                SetField(definition, "definitionId", "cmd.decode");
                SetField(definition, "commandText", "decode");
                SetField(definition, "successResponse", "decoded");
            });

            var ending = CreateAsset<EndingConditionDefinition>(definition =>
            {
                SetField(definition, "definitionId", "ending.delete");
                SetField(definition, "title", "Delete the Compiler");
                SetField(definition, "resultSceneName", "Ending_Good");
            });

            var database = ScriptableObject.CreateInstance<GameDatabase>();
            SetField(database, "chapters", new[] { chapter });
            SetField(database, "puzzles", Array.Empty<PuzzleDefinition>());
            SetField(database, "terminalCommands", new[] { command });
            SetField(database, "encounters", Array.Empty<EncounterDefinition>());
            SetField(database, "loreEntries", Array.Empty<LoreEntryDefinition>());
            SetField(database, "endings", new[] { ending });

            Assert.That(database.GetChapter("chapter.e_main"), Is.SameAs(chapter));
            Assert.That(database.GetCommand("cmd.decode"), Is.SameAs(command));
            Assert.That(database.GetEnding("ending.delete"), Is.SameAs(ending));

            Cleanup(database, chapter, command, ending);
        }

        [Test]
        public void TerminalCommandProcessor_RespectsAliasesAndTriggersFollowUpActions()
        {
            var command = CreateAsset<TerminalCommandDefinition>(definition =>
            {
                SetField(definition, "definitionId", "cmd.decode");
                SetField(definition, "commandText", "decode");
                SetField(definition, "aliases", new[] { "scan" });
                SetField(definition, "targetPuzzleId", "puzzle.soul_link");
                SetField(definition, "completesObjectiveId", "obj.findSoulLink");
                SetField(definition, "revealsLoreId", "lore.2012");
                SetField(definition, "triggerEndingId", "ending.delete");
                SetField(definition, "successResponse", "terminal opened");
                SetField(definition, "failureResponse", "blocked");
            });

            var processor = new TerminalCommandProcessor(new[] { command });
            var context = new FakeTerminalContext();

            var result = processor.Execute("scan soul_link.exe", context);

            Assert.That(result.success, Is.True);
            Assert.That(result.commandId, Is.EqualTo("cmd.decode"));
            Assert.That(result.normalizedCommand, Is.EqualTo("decode"));
            Assert.That(result.output, Is.EqualTo("terminal opened"));
            Assert.That(context.LastPuzzleId, Is.EqualTo("puzzle.soul_link"));
            Assert.That(context.LastPuzzleCommandId, Is.EqualTo("cmd.decode"));
            Assert.That(context.LastPuzzleArguments, Is.EqualTo(new[] { "soul_link.exe" }));
            Assert.That(context.CompletedObjectiveId, Is.EqualTo("obj.findSoulLink"));
            Assert.That(context.UnlockedLoreId, Is.EqualTo("lore.2012"));
            Assert.That(context.TriggeredEndingId, Is.EqualTo("ending.delete"));

            Cleanup(command);
        }

        [Test]
        public void GameSettingsService_RefreshesAndClampsSettingsFromSaveData()
        {
            var host = new GameObject("GameSettingsService");
            var saveService = host.AddComponent<CheckpointSaveService>();
            var settingsService = host.AddComponent<GameSettingsService>();

            var originalAudioVolume = AudioListener.volume;

            try
            {
                saveService.CreateNewSave("chapter.b_storage");
                saveService.CurrentData.settings = new SaveGameData.SettingsData
                {
                    masterVolume = 0.33f,
                    musicVolume = 0.44f,
                    sfxVolume = 0.55f,
                    mouseSensitivity = 1.75f,
                    subtitlesEnabled = false
                };

                settingsService.RefreshFromSaveData();

                Assert.That(settingsService.CurrentSettings, Is.SameAs(saveService.CurrentData.settings));
                Assert.That(settingsService.CurrentSettings.masterVolume, Is.EqualTo(0.33f).Within(0.0001f));
                Assert.That(settingsService.CurrentSettings.mouseSensitivity, Is.EqualTo(1.75f).Within(0.0001f));
                Assert.That(AudioListener.volume, Is.EqualTo(0.33f).Within(0.0001f));

                settingsService.SetMasterVolume(1.4f, false);
                settingsService.SetMouseSensitivity(0.1f, false);
                settingsService.SetSubtitlesEnabled(true, false);

                Assert.That(saveService.CurrentData.settings.masterVolume, Is.EqualTo(1f).Within(0.0001f));
                Assert.That(saveService.CurrentData.settings.mouseSensitivity, Is.EqualTo(0.4f).Within(0.0001f));
                Assert.That(saveService.CurrentData.settings.subtitlesEnabled, Is.True);
                Assert.That(settingsService.GetLookSensitivityMultiplier(), Is.EqualTo(0.4f).Within(0.0001f));
                Assert.That(AudioListener.volume, Is.EqualTo(1f).Within(0.0001f));
            }
            finally
            {
                AudioListener.volume = originalAudioVolume;
                Cleanup(host);
            }
        }

        private static T CreateAsset<T>(Action<T> configure) where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>();
            configure(asset);
            return asset;
        }

        private static void SetField<T>(object target, string fieldName, T value)
        {
            var field = FindField(target.GetType(), fieldName);
            Assert.That(field, Is.Not.Null, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }

        private static FieldInfo FindField(Type type, string fieldName)
        {
            var current = type;
            while (current != null)
            {
                var field = current.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field;
                }

                current = current.BaseType;
            }

            return null;
        }

        private static void Cleanup(params UnityEngine.Object[] objects)
        {
            foreach (var unityObject in objects)
            {
                if (unityObject != null)
                {
                    UnityEngine.Object.DestroyImmediate(unityObject);
                }
            }
        }

        private sealed class FakeTerminalContext : ITerminalExecutionContext
        {
            public string LastPuzzleId { get; private set; }
            public string LastPuzzleCommandId { get; private set; }
            public string[] LastPuzzleArguments { get; private set; } = Array.Empty<string>();
            public string CompletedObjectiveId { get; private set; }
            public string UnlockedLoreId { get; private set; }
            public string TriggeredEndingId { get; private set; }

            public bool IsObjectiveCompleted(string objectiveId)
            {
                return false;
            }

            public bool IsObjectiveActive(string objectiveId)
            {
                return false;
            }

            public bool TrySolvePuzzle(string puzzleId, string commandId, string[] arguments, out string output)
            {
                LastPuzzleId = puzzleId;
                LastPuzzleCommandId = commandId;
                LastPuzzleArguments = arguments ?? Array.Empty<string>();
                output = "terminal opened";
                return true;
            }

            public void CompleteObjective(string objectiveId)
            {
                CompletedObjectiveId = objectiveId;
            }

            public void UnlockLore(string loreId)
            {
                UnlockedLoreId = loreId;
            }

            public void TriggerEnding(string endingId)
            {
                TriggeredEndingId = endingId;
            }
        }
    }
}
