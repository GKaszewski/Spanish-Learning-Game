using UnityEngine;

[CreateAssetMenu(fileName = "NewLanguagePack", menuName = "Game/Language Pack")]
public class LanguagePack : ScriptableObject
{
    public string SourceLanguageName = "";
    public string TargetLanguageName = "";

    [Tooltip("Filename inside StreamingAssets/words/")]
    public string WordsFileName = "";

    public string WordsFilePath =>
        System.IO.Path.Combine(Application.streamingAssetsPath, "words", WordsFileName);
}
