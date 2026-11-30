using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class Data : MonoBehaviour
{
    [System.Serializable]
    class GameData
    {
        public int numLines;
        public List<ScoreEntry> scores = new List<ScoreEntry>();
    }
    
    [Serializable]
    public class ScoreEntry
    {
        public string playerName;
        public int score;
    }

    public string playerName;
    public int highestScore;
    public string currentPlayer;
    public int numLines;
    public int maxScores = 10;
    public List<ScoreEntry> highScores;

    public static Data Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadData()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            GameData data = JsonUtility.FromJson<GameData>(json);
            Instance.highScores = data.scores;
            if (Instance.highScores.Count > 0)
            {
                Instance.playerName = Instance.highScores[0].playerName;
                Instance.highestScore = Instance.highScores[0].score;
            }
            else
            {
                Instance.playerName = "-";
                Instance.highestScore = 0;
            }
            Instance.numLines = data.numLines;
        }
        else
        {
            Instance.playerName = "-";
            Instance.highestScore = 0;
            Instance.highScores = new List<ScoreEntry>();
            Instance.numLines = 6;
        }
    }

    public void SaveData()
    {
        GameData data = new GameData();
        data.numLines = Instance.numLines;
        data.scores = Instance.highScores;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath+"/savefile.json", json);
        Debug.Log("Saved.");
    }
    
    public void AddNewScore(string entryName, int entryScore)
    {
        Instance.highScores.Add(new ScoreEntry { playerName = entryName, score = entryScore });
        // Sort scores by score value (descending)
        Instance.highScores = Instance.highScores
            .OrderByDescending(s => s.score)
            .ToList();
        
        // Trim the list if it exceeds the maximum
        if (Instance.highScores.Count > maxScores)
        {
            Instance.highScores = Instance.highScores
                .Take(maxScores)
                .ToList();
        }
        // Update display variables
        playerName = Instance.highScores[0].playerName;
        highestScore = Instance.highScores[0].score;
    }

    public void SetCurrentPlayer(string pname)
    {
        Instance.currentPlayer = pname;
    }

    public void SetNumLines(int numL)
    {
        Instance.numLines = numL;
    }
}
