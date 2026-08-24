using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SessionState", menuName = "Game/State/Session State")]
public class SessionState : ScriptableObject
{
    [NonSerialized] private int guessed;
    [NonSerialized] private int skipped;
    [NonSerialized] private int allEnemies;
    [NonSerialized] private int currentWave;
    [NonSerialized] private bool isPlayerMoving;

    public int Guessed
    {
        get => guessed;
        set { guessed = value; OnSessionChanged?.Invoke(); }
    }

    public int Skipped
    {
        get => skipped;
        set { skipped = value; OnSessionChanged?.Invoke(); }
    }

    public int AllEnemies
    {
        get => allEnemies;
        set { allEnemies = value; OnEnemyCountChanged?.Invoke(allEnemies); }
    }

    public int CurrentWave
    {
        get => currentWave;
        set { currentWave = value; OnSessionChanged?.Invoke(); }
    }

    public bool IsPlayerMoving
    {
        get => isPlayerMoving;
        set => isPlayerMoving = value;
    }

    public event Action OnSessionChanged;
    public event Action<int> OnEnemyCountChanged;

    public void Reset()
    {
        OnSessionChanged = null;
        OnEnemyCountChanged = null;
        guessed = 0;
        skipped = 0;
        allEnemies = 0;
        currentWave = 0;
        isPlayerMoving = false;
    }

    private void OnEnable()
    {
        Reset();
    }
}
