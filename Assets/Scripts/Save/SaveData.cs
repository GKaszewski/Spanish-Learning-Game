using System.Collections.Generic;

public class SaveData
{
    public const int CurrentVersion = 1;

    public int Version = CurrentVersion;
    public Dictionary<DifficultyLevel, int> HighScores = new Dictionary<DifficultyLevel, int>();
    public int TotalWordsGuessed;
    public int TotalWordsSkipped;
    public List<string> EncounteredWords = new List<string>();
    public List<RunResult> RunHistory = new List<RunResult>();
    public SavedSettings Settings = new SavedSettings();
}

public class SavedSettings
{
    public DifficultyLevel Difficulty = DifficultyLevel.Easy;
    public TranslationDirection Direction = TranslationDirection.SourceToTarget;
    public bool HintsEnabled;
}
