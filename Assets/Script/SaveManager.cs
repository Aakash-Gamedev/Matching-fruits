using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class SaveManager {
    [System.Serializable]
    public class CardState {
        public int cardIndex;
        public bool isMatched;
    }

    [System.Serializable]
    public class SaveData {
        public int score;
        public int rows;
        public int cols;
        public List<CardState> cardStates;
    }

    private static string savePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save(SaveData data) {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public static SaveData Load() {
        if (!File.Exists(savePath)) return null;
        string json = File.ReadAllText(savePath);
        return JsonUtility.FromJson<SaveData>(json);
    }
}

