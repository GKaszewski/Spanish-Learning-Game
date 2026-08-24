using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuUI : MonoBehaviour
{
    [Header("State")]
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private ScoreState scoreState;
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private GameFlowController gameFlow;

    [Header("Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject exitButton;

    [Header("Settings Controls")]
    [SerializeField] private Slider difficultySlider;
    [SerializeField] private Toggle hintsToggle;
    [SerializeField] private TMP_Text highScoreText;

    [Header("Difficulty Profiles")]
    [SerializeField] private DifficultyProfile[] difficulties;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

#if UNITY_WEBGL
        if (exitButton != null) exitButton.SetActive(false);
#endif
    }

    private void Start()
    {
        if (hintsToggle != null)
            hintsToggle.isOn = gameSettings.HintsEnabled;

        UpdateHighScoreDisplay();
    }

    public void StartGame() => gameFlow.StartGame();

    public void ExitGame()
    {
        saveManager.Save();
        Application.Quit();
    }

    public void ShowSettings()
    {
        settingsPanel.SetActive(true);
        menuPanel.SetActive(false);
    }

    public void HideSettings()
    {
        settingsPanel.SetActive(false);
        menuPanel.SetActive(true);
        saveManager.Save();
    }

    public void SetDifficulty()
    {
        var index = (int)difficultySlider.value;
        if (index >= 0 && index < difficulties.Length)
            gameSettings.ActiveDifficulty = difficulties[index];
    }

    public void SetHints()
    {
        gameSettings.HintsEnabled = hintsToggle.isOn;
    }

    public void SetDirectionSourceToTarget()
    {
        gameSettings.Direction = TranslationDirection.SourceToTarget;
    }

    public void SetDirectionTargetToSource()
    {
        gameSettings.Direction = TranslationDirection.TargetToSource;
    }

    private void UpdateHighScoreDisplay()
    {
        if (highScoreText == null) return;
        var hs = scoreState.GetHighScore(DifficultyLevel.Easy);
        highScoreText.text = $"HIGHSCORE: {hs}";
    }
}
