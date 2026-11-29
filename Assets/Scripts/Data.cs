using System;
using System.IO;
using UnityEngine;

public class Data : MonoBehaviour
{
    [System.Serializable]
    class GameData
    {
        public string playerName;
        public int highestScore;
    }

    public string playerName;
    public int highestScore;
    public string currentPlayer;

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
            playerName = data.playerName;
            highestScore = data.highestScore;
        }
        else
        {
            playerName = "-";
            highestScore = 0;
        }
    }

    public void SaveData()
    {
        GameData data = new GameData();
        data.playerName = playerName;
        data.highestScore = highestScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath+"/savefile.json", json);
    }

    public void UpdateScore(string pname, int score)
    {
        Instance.highestScore = score;
        Instance.playerName = pname;
    }

    public void SetCurrentPlayer(string pname)
    {
        Instance.currentPlayer = pname;
    }
}
