using System;
using System.IO;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public string PlayerName { get; private set; }
    public ScoreData BestPlayer { get; private set; }

    private string SavePath => Application.persistentDataPath + "/savefile.json";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
        Save();
    }

    public void SubmitScore(string name, int score)
    {
        if (BestPlayer == null || score > BestPlayer.score)
        {
            BestPlayer = new ScoreData
            {
                playerName = name,
                score = score
            };

            Save();
        }
    }

    private void Load()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            PlayerName = data.currentPlayerName;
            BestPlayer = data.best;
        }

        if (string.IsNullOrEmpty(PlayerName))
        {
            PlayerName = "Player";
        }

        if (BestPlayer == null)
        {
            BestPlayer = new ScoreData
            {
                playerName = "Nobody",
                score = 0
            };
        }
    }

    private void Save()
    {
        SaveData data = new SaveData
        {
            currentPlayerName = PlayerName,
            best = BestPlayer
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(SavePath, json);
    }
}

[Serializable]
public class SaveData
{
    public string currentPlayerName;
    public ScoreData best;
}

[Serializable]
public class ScoreData
{
    public string playerName;
    public int score;
}