using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ScoreState", menuName = "Game/State/Score State")]
public class ScoreState : ScriptableObject
{
    [NonSerialized] private int currentPoints;
    [NonSerialized] private Dictionary<DifficultyLevel, int> highScores = new Dictionary<DifficultyLevel, int>();

    public int CurrentPoints
    {
        get => currentPoints;
        set
        {
            currentPoints = value;
            OnPointsChanged?.Invoke(currentPoints);
        }
    }

    public event Action<int> OnPointsChanged;

    public void ResetPoints()
    {
        OnPointsChanged = null;
        currentPoints = 0;
    }

    public int GetHighScore(DifficultyLevel difficulty)
    {
        return highScores.TryGetValue(difficulty, out var score) ? score : 0;
    }

    public void SetHighScore(DifficultyLevel difficulty, int score)
    {
        highScores[difficulty] = score;
    }

    public bool TryUpdateHighScore(DifficultyLevel difficulty, int score)
    {
        var current = GetHighScore(difficulty);
        if (score > current)
        {
            SetHighScore(difficulty, score);
            return true;
        }
        return false;
    }

    public Dictionary<DifficultyLevel, int> GetAllHighScores()
    {
        return new Dictionary<DifficultyLevel, int>(highScores);
    }

    public void LoadHighScores(Dictionary<DifficultyLevel, int> scores)
    {
        highScores = new Dictionary<DifficultyLevel, int>(scores);
    }

    private void OnEnable()
    {
        currentPoints = 0;
        if (highScores == null)
            highScores = new Dictionary<DifficultyLevel, int>();
    }
}
