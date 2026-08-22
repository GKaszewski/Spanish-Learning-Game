using Hertzole.GoldPlayer;
using UnityEngine;

[RequireComponent(typeof(GoldPlayerController))]
public class GoldPlayerAdapter : MonoBehaviour, IPlayerController
{
    private GoldPlayerController controller;

    [SerializeField] private SessionState sessionState;

    public bool IsMoving => controller != null && controller.Velocity.sqrMagnitude > 0.01f;

    public void SetEnabled(bool enabled)
    {
        if (controller != null)
            controller.enabled = enabled;
    }

    private void Awake()
    {
        controller = GetComponent<GoldPlayerController>();
    }

    private void Update()
    {
        if (sessionState != null)
            sessionState.IsPlayerMoving = IsMoving;
    }
}
