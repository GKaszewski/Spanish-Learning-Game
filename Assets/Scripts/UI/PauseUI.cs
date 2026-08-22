using UnityEngine;

public class PauseUI : MonoBehaviour
{
    private bool isPaused;
    private IPlayerController playerController;
    private CombatController combatController;

    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject bgOverlay;
    [SerializeField] private BlurController blurController;

    private void Start()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
            playerController = player.GetComponent<IPlayerController>();
        combatController = FindAnyObjectByType<CombatController>();
        isPaused = false;
    }

    private void Update()
    {
        var pauseKey = Application.platform == RuntimePlatform.WebGLPlayer
            ? KeyCode.P
            : KeyCode.Escape;

        if (Input.GetKeyDown(pauseKey) && pausePanel != null)
            TogglePause();
    }

    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Resume()
    {
        playerController?.SetEnabled(true);
        if (combatController != null) combatController.enabled = true;
        if (blurController != null) blurController.SetBlur(false);
        pausePanel.SetActive(false);
        bgOverlay.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        isPaused = false;
    }

    private void Pause()
    {
        playerController?.SetEnabled(false);
        if (combatController != null) combatController.enabled = false;
        if (blurController != null) blurController.SetBlur(true);
        pausePanel.SetActive(true);
        bgOverlay.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void GoToMenu()
    {
        GameFlowController.Instance?.SaveManager?.Save();
        Time.timeScale = 1f;
        GameFlowController.Instance?.GoToMenu();
    }

    public void GoToMenuWithoutSaving()
    {
        Time.timeScale = 1f;
        GameFlowController.Instance?.GoToMenu();
    }
}
