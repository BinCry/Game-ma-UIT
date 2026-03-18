using System;
using System.IO;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public static class SaveFileSerializer
    {
        public static string Serialize(SaveGameData data)
        {
            data.savedAtUtc = DateTime.UtcNow.ToString("O");
            return JsonUtility.ToJson(data, true);
        }

        public static SaveGameData Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new SaveGameData();
            }

            return JsonUtility.FromJson<SaveGameData>(json) ?? new SaveGameData();
        }

        public static void WriteToFile(string filePath, SaveGameData data)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, Serialize(data));
        }

        public static SaveGameData ReadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            return Deserialize(File.ReadAllText(filePath));
        }
    }
}
