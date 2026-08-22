using UnityEngine;

[CreateAssetMenu(fileName = "NewDifficulty", menuName = "Game/Difficulty Profile")]
public class DifficultyProfile : ScriptableObject
{
    public DifficultyLevel Level = DifficultyLevel.Easy;

    [Header("Time")]
    public float TimeScale = 0.25f;

    [Header("Scoring")]
    public int PointsOnCorrect = 10;
    public int PointsOnCorrectWithHints = 5;
    public int PointsOnSkip = -10;
    public int PointsOnSkipWithHints = -5;

    [Header("Wrong Answer")]
    public WrongAnswerAction WrongAnswerAction = WrongAnswerAction.Nothing;
    public float WrongAnswerDamage = 5f;
}
