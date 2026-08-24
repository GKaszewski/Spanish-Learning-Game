using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLevel", menuName = "Game/Level Definition")]
public class LevelDefinition : ScriptableObject
{
    public List<WaveEntry> Waves = new List<WaveEntry>();
    public float WaveBreakDuration = 10f;
    public WinCondition WinCondition;
    public LossCondition LossCondition;
}
