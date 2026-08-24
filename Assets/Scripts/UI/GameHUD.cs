using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private ScoreState scoreState;
    [SerializeField] private SessionState sessionState;
    [SerializeField] private PlayerHealthController playerHealth;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text waveText;

    private void OnEnable()
    {
        scoreState.OnPointsChanged += UpdatePoints;
        if (playerHealth != null)
            playerHealth.OnHealthChanged += UpdateHealth;
        sessionState.OnSessionChanged += UpdateWave;

        UpdatePoints(scoreState.CurrentPoints);
        if (playerHealth != null) UpdateHealth(playerHealth.Health);
        UpdateWave();
    }

    private void OnDisable()
    {
        scoreState.OnPointsChanged -= UpdatePoints;
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealth;
        sessionState.OnSessionChanged -= UpdateWave;
    }

    private void UpdatePoints(int points)
    {
        if (pointsText != null) pointsText.text = $"Points: {points}";
    }

    private void UpdateHealth(float health)
    {
        if (healthText != null) healthText.text = $"{health}%";
    }

    private void UpdateWave()
    {
        if (waveText != null) waveText.text = $"WAVE: {sessionState.CurrentWave}";
    }
}
