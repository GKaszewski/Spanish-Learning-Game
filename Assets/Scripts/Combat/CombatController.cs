using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CombatController : MonoBehaviour
{
    private CombatState state = CombatState.Idle;
    private WordPair currentWord;
    private GameObject currentEnemy;
    private EnemyController currentEnemyController;
    private DepthOfField blur;
    private IPlayerController playerController;

    [Header("References")]
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private ScoreState scoreState;
    [SerializeField] private SessionState sessionState;
    [SerializeField] private WordBank wordBank;
    [SerializeField] private Volume postVolume;

    [Header("UI")]
    [SerializeField] private GameObject responseTool;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject bgOverlay;
    [SerializeField] private TMP_InputField textField;
    [SerializeField] private TMP_Text wordText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text hintsLabel;

    [Header("Targeting")]
    [SerializeField] private LayerMask targetLayer;

    public event Action<WordPair> OnChallengeStarted;
    public event Action OnChallengeEnded;
    public event Action<GameObject> OnEnemyKilled;

    private void Awake()
    {
        playerController = GetComponent<IPlayerController>();
        responseTool.SetActive(false);
        postVolume.profile.TryGet(out blur);
        SetBlur(false);
    }

    private void Update()
    {
        if (state != CombatState.Idle) return;
        if (!Input.GetMouseButtonDown(0)) return;

        var ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (!Physics.Raycast(ray, out var hit, 100f, targetLayer)) return;
        if (!hit.collider.CompareTag("Enemy")) return;

        currentEnemy = hit.collider.gameObject;
        currentEnemyController = currentEnemy.GetComponent<EnemyController>();
        if (currentEnemyController == null) return;

        StartChallenge();
    }

    private void StartChallenge()
    {
        if (!wordBank.IsLoaded) return;

        currentWord = currentEnemyController.AssignedWord ?? wordBank.GetRandomUnusedWord();
        if (currentWord == null) return;

        currentEnemyController.AssignWord(currentWord);
        state = CombatState.Challenging;

        var direction = gameSettings.Direction;
        wordText.text = TranslationChecker.GetDisplayWord(currentWord, direction);

        var hintsOn = gameSettings.HintsEnabled;
        hintText.enabled = hintsOn;
        hintsLabel.enabled = hintsOn;
        if (hintsOn)
            hintText.text = TranslationChecker.GetHint(currentWord, direction, 3);

        EnterChallengeMode();
        textField.onValueChanged.AddListener(OnInputChanged);
        OnChallengeStarted?.Invoke(currentWord);
    }

    private void OnInputChanged(string text)
    {
        if (!TranslationChecker.Check(text, currentWord, gameSettings.Direction))
        {
            if (text.Length > 0 && gameSettings.ActiveDifficulty.WrongAnswerAction == WrongAnswerAction.CloseChallenge)
            {
                var expected = TranslationChecker.GetExpectedAnswer(currentWord, gameSettings.Direction);
                if (text.Length >= expected.Length)
                    EndChallenge();
            }
            return;
        }

        var points = ChallengeResolver.GetPointsForCorrect(
            gameSettings.ActiveDifficulty, gameSettings.HintsEnabled);
        scoreState.CurrentPoints += points;
        sessionState.Guessed++;

        currentEnemyController.Kill();
        currentEnemyController.ClearWord();
        OnEnemyKilled?.Invoke(currentEnemy);
        EndChallenge();
    }

    public void Skip()
    {
        var points = ChallengeResolver.GetPointsForSkip(
            gameSettings.ActiveDifficulty, gameSettings.HintsEnabled);
        scoreState.CurrentPoints += points;
        sessionState.Skipped++;

        currentEnemyController.ClearWord();
        EndChallenge();
    }

    public void Cancel()
    {
        EndChallenge();
    }

    private void EndChallenge()
    {
        textField.onValueChanged.RemoveListener(OnInputChanged);
        ExitChallengeMode();
        state = CombatState.Idle;
        OnChallengeEnded?.Invoke();
    }

    private void EnterChallengeMode()
    {
        crosshair.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        playerController?.SetEnabled(false);
        Time.timeScale = gameSettings.ActiveDifficulty.TimeScale;
        SetBlur(true);
        responseTool.SetActive(true);
        bgOverlay.SetActive(true);
    }

    private void ExitChallengeMode()
    {
        bgOverlay.SetActive(false);
        responseTool.SetActive(false);
        SetBlur(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        crosshair.SetActive(true);
        playerController?.SetEnabled(true);
        textField.text = "";
    }

    private void SetBlur(bool active)
    {
        if (blur != null) blur.active = active;
    }
}
