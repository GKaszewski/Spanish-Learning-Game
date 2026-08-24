using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowController : MonoBehaviour
{
    private static GameFlowController instance;
    private RunResult lastRunResult;

    [SerializeField] private ScoreState scoreState;
    [SerializeField] private SessionState sessionState;
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private SaveManager saveManager;

    public static GameFlowController Instance => instance;
    public RunResult LastRunResult => lastRunResult;
    public SaveManager SaveManager => saveManager;

    public event Action<RunResult> OnRunFinished;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(SceneNames.Menu);
    }

    public void StartGame()
    {
        scoreState.ResetPoints();
        sessionState.Reset();
        SceneManager.LoadSceneAsync(SceneNames.Game);
    }

    public void EndGame(bool won)
    {
        var result = BuildRunResult();
        lastRunResult = result;

        scoreState.TryUpdateHighScore(gameSettings.ActiveDifficulty.Level, result.Score);
        saveManager.RecordFinishedRun(result);

        OnRunFinished?.Invoke(result);
        Time.timeScale = 1f;

        SceneManager.LoadSceneAsync(won ? SceneNames.WinScreen : SceneNames.GameOver);
    }

    private RunResult BuildRunResult()
    {
        return new RunResult(
            difficulty: gameSettings.ActiveDifficulty.Level,
            score: scoreState.CurrentPoints,
            guessed: sessionState.Guessed,
            skipped: sessionState.Skipped,
            timestamp: System.DateTime.UtcNow.ToString("o")
        );
    }
}
