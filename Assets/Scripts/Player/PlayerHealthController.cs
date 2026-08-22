using System;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    private float currentHealth;
    private AudioSource audioSource;

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private AudioClip hurtSound;

    public float Health => currentHealth;
    public float MaxHealth => maxHealth;

    public event Action<float> OnHealthChanged;
    public event Action OnPlayerDied;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
    }

    public bool IsDead => currentHealth <= 0;

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth);

        if (audioSource != null && hurtSound != null)
            audioSource.PlayOneShot(hurtSound);

        if (currentHealth <= 0)
            OnPlayerDied?.Invoke();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }
}
