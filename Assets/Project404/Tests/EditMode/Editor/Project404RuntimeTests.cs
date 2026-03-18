using NUnit.Framework;
using UnityEngine;
using Project404.Core;
using Project404.Data;
using Project404.Systems;

namespace Project404.Tests.EditMode
{
    public sealed class Project404RuntimeTests
    {
        [Test]
        public void SaveSerializer_RoundTrip_PreservesKeyFields()
        {
            var original = GameSaveData.CreateDefault();
            original.CurrentChapterId = "chapter_e";
            original.CurrentSceneName = "E_Main";
            original.EndingPath = EndingPathType.Bad;
            original.MentalStateNormalized = 0.42f;
            original.MentalStateSeed = 404;
            original.Player.Position = new Vector3(1f, 2f, 3f);
            original.Player.RotationEuler = new Vector3(10f, 20f, 30f);
            original.UnlockedLoreIds.Add("lore_2012");
            original.Objectives.Add(new ObjectiveSaveState
            {
                ObjectiveId = "objective_find_code",
                Status = ObjectiveStatus.Active,
                Progress = 0.5f
            });
            original.Puzzles.Add(new PuzzleSaveState
            {
                PuzzleId = "puzzle_soul_link",
                Status = PuzzleStatus.Active,
                CurrentStepId = "step_1",
                LastMessage = "boot"
            });
            original.Settings.MasterVolume = 0.75f;
            original.Settings.MouseSensitivity = 1.25f;

            var json = Project404SaveSerializer.Serialize(original, false);
            var restored = Project404SaveSerializer.Deserialize(json);

            Assert.That(restored.CurrentChapterId, Is.EqualTo("chapter_e"));
            Assert.That(restored.CurrentSceneName, Is.EqualTo("E_Main"));
            Assert.That(restored.EndingPath, Is.EqualTo(EndingPathType.Bad));
            Assert.That(restored.MentalStateNormalized, Is.EqualTo(0.42f).Within(0.0001f));
            Assert.That(restored.MentalStateSeed, Is.EqualTo(404));
            Assert.That(restored.Player.Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(restored.UnlockedLoreIds, Has.Count.EqualTo(1));
            Assert.That(restored.Objectives, Has.Count.EqualTo(1));
            Assert.That(restored.Puzzles, Has.Count.EqualTo(1));
            Assert.That(restored.Objectives[0].Status, Is.EqualTo(ObjectiveStatus.Active));
            Assert.That(restored.Puzzles[0].Status, Is.EqualTo(PuzzleStatus.Active));
            Assert.That(restored.Settings.MasterVolume, Is.EqualTo(0.75f).Within(0.0001f));
        }

        [Test]
        public void ObjectiveTracker_ActivatingAndCompletingObjective_UpdatesState()
        {
            var trackerObject = new GameObject("ObjectiveTracker");
            var tracker = trackerObject.AddComponent<ObjectiveTracker>();

            var objective = ScriptableObject.CreateInstance<ObjectiveDefinition>();
            objective.name = "objective_find_soul_link";
            objective.title = "Find Soul_Link.exe";

            tracker.RegisterDefinitions(new[] { objective });
            var activated = tracker.SetActiveObjectives(new[] { "objective_find_soul_link" });
            var completed = tracker.TryCompleteObjective("objective_find_soul_link", 1f);

            Assert.That(activated, Is.True);
            Assert.That(completed, Is.True);
            Assert.That(tracker.IsCompleted("objective_find_soul_link"), Is.True);
            Assert.That(tracker.TryGetState("objective_find_soul_link", out var state), Is.True);
            Assert.That(state.Status, Is.EqualTo(ObjectiveStatus.Completed));
            Assert.That(state.Progress, Is.EqualTo(1f).Within(0.0001f));

            Object.DestroyImmediate(objective);
            Object.DestroyImmediate(trackerObject);
        }

        [Test]
        public void PhoneTerminalSystem_ExecutesRegisteredCommand()
        {
            var terminalObject = new GameObject("PhoneTerminal");
            var terminal = terminalObject.AddComponent<PhoneTerminalSystem>();

            var command = ScriptableObject.CreateInstance<TerminalCommandDefinition>();
            command.name = "decode";
            command.title = "Decode";
            command.defaultResponse = "decoded";
            command.requiredAccess = TerminalAccessLevel.Guest;
            command.aliases = new[] { "scan" };

            terminal.RegisterCommand(command, context =>
            {
                Assert.That(context.Arguments, Has.Length.EqualTo(1));
                Assert.That(context.Arguments[0], Is.EqualTo("soul_link.exe"));
                return TerminalCommandResult.SuccessResult(context.Definition.Id, "terminal opened", context.Arguments);
            });

            var result = terminal.Execute("scan soul_link.exe");

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo("terminal opened"));
            Assert.That(result.CommandId, Is.EqualTo("decode"));

            Object.DestroyImmediate(command);
            Object.DestroyImmediate(terminalObject);
        }
    }
}
