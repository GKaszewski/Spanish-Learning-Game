using System.IO;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Word Loading")]
    [SerializeField] private WordBank wordBank;
    [SerializeField] private ApiWordProvider apiWordProvider;
    [SerializeField] private GameSettings gameSettings;

    [Header("Game Scene Wiring")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerHealthController playerHealth;

    private void Start()
    {
        LoadWords();
        WireEvents();
    }

    private void LoadWords()
    {
        var languagePack = gameSettings.ActiveLanguagePack;
        string filePath;
        if (languagePack != null && !string.IsNullOrEmpty(languagePack.WordsFileName))
            filePath = languagePack.WordsFilePath;
        else
        {
            Debug.LogWarning("No language pack or WordsFileName configured on GameSettings");
            return;
        }
        IWordProvider provider = new FileWordProvider(filePath, this);

        provider.LoadWords(words =>
        {
            wordBank.SetWords(words);
            Debug.Log($"Loaded {words.Count} words");
        });

        if (apiWordProvider != null)
        {
            apiWordProvider.LoadWords(apiWords =>
            {
                if (apiWords.Count > 0)
                {
                    wordBank.SetWords(apiWords);
                    Debug.Log($"Updated from API: {apiWords.Count} words");
                }
            });
        }
    }

    private void WireEvents()
    {
        var gameFlow = GameFlowController.Instance;
        if (gameFlow == null)
        {
            Debug.LogWarning("GameFlowController not found — start from Menu scene");
            return;
        }

        if (enemySpawner != null)
            enemySpawner.OnAllWavesComplete += () => gameFlow.EndGame(won: true);

        if (playerHealth != null)
            playerHealth.OnPlayerDied += () => gameFlow.EndGame(won: false);
    }
}
