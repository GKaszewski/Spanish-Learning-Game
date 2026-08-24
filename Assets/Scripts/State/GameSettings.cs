using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Game/State/Game Settings")]
public class GameSettings : ScriptableObject
{
    public DifficultyProfile ActiveDifficulty;
    public LanguagePack ActiveLanguagePack;
    public TranslationDirection Direction = TranslationDirection.SourceToTarget;
    public bool HintsEnabled;
}
