using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private int currentWaveIndex;
    private int enemiesRemainingToSpawn;
    private int enemiesAlive;
    private SpawnPoint[] spawnPoints;
    private bool spawningComplete;

    [SerializeField] private LevelDefinition levelDefinition;
    [SerializeField] private SessionState sessionState;
    [SerializeField] private WordBank wordBank;
    [SerializeField] private ObjectPooler pooler;

    public event Action OnAllWavesComplete;
    public event Action<int> OnWaveStarted;

    private void Awake()
    {
        spawnPoints = FindObjectsByType<SpawnPoint>();
    }

    private void Start()
    {
        currentWaveIndex = 0;
        spawningComplete = false;
        StartWave();
    }

    private void StartWave()
    {
        if (currentWaveIndex >= levelDefinition.Waves.Count)
        {
            spawningComplete = true;
            return;
        }

        var wave = levelDefinition.Waves[currentWaveIndex];
        sessionState.CurrentWave = currentWaveIndex + 1;
        OnWaveStarted?.Invoke(currentWaveIndex + 1);

        enemiesRemainingToSpawn = wave.Count;
        StartCoroutine(SpawnWave(wave));
    }

    private IEnumerator SpawnWave(WaveEntry wave)
    {
        for (int i = 0; i < wave.Count; i++)
        {
            SpawnEnemy(wave);
            enemiesRemainingToSpawn--;
            yield return new WaitForSeconds(wave.SpawnDelay);
        }
    }

    private void SpawnEnemy(WaveEntry wave)
    {
        var enemyObj = pooler.GetPooledObject(0);
        if (enemyObj == null) return;

        var spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        enemyObj.transform.position = spawnPoint.transform.position;

        var controller = enemyObj.GetComponent<EnemyController>();
        if (controller != null)
        {
            if (wave.EnemyDefinition != null)
                controller.SetDefinition(wave.EnemyDefinition);

            var word = wordBank.GetRandomUnusedWord();
            if (word != null)
                controller.AssignWord(word);

            controller.OnKilled -= OnEnemyKilled;
            controller.OnKilled += OnEnemyKilled;
        }

        enemyObj.SetActive(true);
        enemiesAlive++;
        sessionState.AllEnemies = enemiesAlive;
    }

    private void OnEnemyKilled(EnemyController enemy)
    {
        enemy.OnKilled -= OnEnemyKilled;
        enemiesAlive--;
        sessionState.AllEnemies = enemiesAlive;

        if (enemiesAlive <= 0 && enemiesRemainingToSpawn <= 0)
        {
            currentWaveIndex++;

            if (spawningComplete || currentWaveIndex >= levelDefinition.Waves.Count)
            {
                OnAllWavesComplete?.Invoke();
            }
            else
            {
                StartCoroutine(WaveBreak());
            }
        }
    }

    private IEnumerator WaveBreak()
    {
        yield return new WaitForSeconds(levelDefinition.WaveBreakDuration);
        StartWave();
    }
}
