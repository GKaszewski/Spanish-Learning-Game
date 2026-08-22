using System;

[Serializable]
public class RunResult
{
    public DifficultyLevel Difficulty;
    public int Score;
    public int Guessed;
    public int Skipped;
    public string Timestamp;

    public RunResult() { }

    public RunResult(DifficultyLevel difficulty, int score, int guessed, int skipped, string timestamp)
    {
        Difficulty = difficulty;
        Score = score;
        Guessed = guessed;
        Skipped = skipped;
        Timestamp = timestamp;
    }
}
