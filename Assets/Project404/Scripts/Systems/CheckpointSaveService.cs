using System.IO;
using UnityEngine;
using Project404.Core;

namespace Project404.Systems
{
    public sealed class CheckpointSaveService : MonoBehaviour
    {
        [SerializeField] private string saveFileName = Project404SaveSerializer.DefaultSaveFileName;
        [SerializeField] private string customSaveDirectory = string.Empty;
        [SerializeField] private bool prettyPrint = true;

        public string LastSavePath { get; private set; } = string.Empty;

        public bool Save(GameSaveData data)
        {
            var savePath = ResolveSavePath();
            EnsureDirectoryExists(savePath);

            File.WriteAllText(savePath, Project404SaveSerializer.Serialize(data, prettyPrint));
            LastSavePath = savePath;
            return true;
        }

        public bool TryLoad(out GameSaveData data)
        {
            var savePath = ResolveSavePath();
            if (!File.Exists(savePath))
            {
                data = GameSaveData.CreateDefault();
                return false;
            }

            data = Project404SaveSerializer.Deserialize(File.ReadAllText(savePath));
            LastSavePath = savePath;
            return true;
        }

        public bool DeleteSave()
        {
            var savePath = ResolveSavePath();
            if (!File.Exists(savePath))
            {
                return false;
            }

            File.Delete(savePath);
            return true;
        }

        public bool HasSave()
        {
            return File.Exists(ResolveSavePath());
        }

        private string ResolveSavePath()
        {
            if (string.IsNullOrWhiteSpace(customSaveDirectory))
            {
                return Project404SaveSerializer.GetDefaultSavePath(saveFileName);
            }

            return Path.Combine(customSaveDirectory, saveFileName);
        }

        private static void EnsureDirectoryExists(string savePath)
        {
            var directory = Path.GetDirectoryName(savePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
