using System;

[Serializable]
public enum TranslationDirection
{
    SourceToTarget = 0,
    TargetToSource = 1
}

[Serializable]
public enum DifficultyLevel
{
    Easy = 0,
    Medium = 1,
    Hard = 2,
    Hardcore = 3
}

[Serializable]
public enum WrongAnswerAction
{
    Nothing = 0,
    CloseChallenge = 1,
    TakeDamage = 2
}

[Serializable]
public enum WinConditionType
{
    SurviveAllWaves = 0,
    TranslateNWords = 1,
    SurviveTime = 2
}

[Serializable]
public enum LossConditionType
{
    PlayerDead = 0,
    TooManySkipped = 1
}
