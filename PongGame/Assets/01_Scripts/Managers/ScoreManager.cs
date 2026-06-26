using System.IO;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    public int pointsToWin = 5;
    
    public int LeftScore  { get; private set; } = 0;
    public int RightScore { get; private set; } = 0;
    
    public bool isGameOver { get; private set; } = false;
    
    private string _savePath;
    
    public System.Action<int, int> OnScoreChanged;
    public System.Action<string>   OnGameWon;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance  = this;
        _savePath = Application.persistentDataPath + "/pong_save.json";
    }
    

    public void AddPoint(bool leftPlayerScored)
    {
        if (isGameOver) return;

        if (leftPlayerScored)
            LeftScore++;
        else
            RightScore++;

        OnScoreChanged?.Invoke(LeftScore, RightScore);

        if (LeftScore >= pointsToWin || RightScore >= pointsToWin)
        {
            isGameOver     = true;
            Time.timeScale = 0f;
            string winner  = LeftScore >= pointsToWin ? "PLAYER 1" : "PLAYER 2";
            OnGameWon?.Invoke(winner);
        }
    }
    

    public void ResetScores()
    {
        LeftScore  = 0;
        RightScore = 0;
        isGameOver = false;
        OnScoreChanged?.Invoke(LeftScore, RightScore);
        Debug.Log("Scores reset");
    }
    

    public void SaveScores()
    {
        SaveData data = new SaveData
        {
            leftScore = LeftScore,
            rightScore = RightScore
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(_savePath, json);
    }

    public bool LoadScores()
    {
        if (!File.Exists(_savePath))
        {
            return false;
        }

        string   json = File.ReadAllText(_savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        LeftScore = data.leftScore;
        RightScore = data.rightScore;

        OnScoreChanged?.Invoke(LeftScore, RightScore);
        return true;
    }

    public bool HasSaveFile()
    {
        return File.Exists(_savePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(_savePath))
        {
            File.Delete(_savePath);
        }
    }
    

    [System.Serializable]
    private class SaveData
    {
        public int leftScore;
        public int rightScore;
    }
}