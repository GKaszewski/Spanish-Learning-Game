using TMPro;
using UnityEngine;

public class EndScreenUI : MonoBehaviour
{
    [SerializeField] private ScoreState scoreState;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text guessedText;
    [SerializeField] private TMP_Text skippedText;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        var result = GameFlowController.Instance?.LastRunResult;
        if (result != null)
        {
            if (pointsText != null) pointsText.text = $"POINTS: {result.Score}";
            if (highScoreText != null)
                highScoreText.text = $"HIGHSCORE: {scoreState.GetHighScore(result.Difficulty)}";
            if (guessedText != null) guessedText.text = $"GUESSED: {result.Guessed}";
            if (skippedText != null) skippedText.text = $"SKIPPED: {result.Skipped}";
        }
    }

    public void GoToMenu() => GameFlowController.Instance?.GoToMenu();
}
