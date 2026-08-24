using System;
using UnityEngine;

[Serializable]
public class WaveEntry
{
    public EnemyDefinition EnemyDefinition;
    public int Count = 5;
    public float SpawnDelay = 2f;
}
