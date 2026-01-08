using System;
using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private WaveConfig[] waves;
    private SpawnerState state;
    private int aliveCount;
    private int enemyStreams;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = SpawnerState.Idle;
        aliveCount = 0;
        enemyStreams = 0;
        RunWaves();
    }

    public void RunWaves()
    {
        StartCoroutine(WaveCoroutine());
    }

    IEnumerator WaveCoroutine()
    {
        if (state == SpawnerState.Idle)
        {
            state = SpawnerState.WaitingToStart;
            for (int currentWaveNumber = 0; currentWaveNumber < waves.Length; currentWaveNumber++)
            {
                state = SpawnerState.Spawning;
                WaveConfig wave = waves[currentWaveNumber];
                EnemySpawnData[] enemies = waves[currentWaveNumber].enemies;

                yield return new WaitForSeconds(wave.timeBeforeWaveStarts);
                foreach (EnemySpawnData enemy in enemies)
                {
                    enemyStreams++;
                    StartCoroutine(SpawnEnemies(enemy.count, enemy.timeBetweenSpawns, enemy.enemyPrefab, enemy.timeBeforeFirstSpawn));
                }
                Debug.Log("alive count: " + aliveCount + " enemy streams: " + enemyStreams);
                yield return new WaitUntil(() => aliveCount == 0 && enemyStreams == 0);
                Debug.Log("next wave start");
            }
        }
    }

    public void SubscribeToEnemyDeath(Enemy enemy)
    {
        enemy.OneEnemyDeath += OnEnemyDeath;
    }

    IEnumerator SpawnEnemies(int count, float timeBetweenSpawns, GameObject enemy, float timeBeforeFirstSpawn)
    {
        yield return new WaitForSeconds(timeBeforeFirstSpawn);
        for (int i = 0; i < count; i++)
        {
            GameObject newSpawn = Instantiate(enemy, transform.position, transform.rotation);
            Enemy newSpawnEnemy = newSpawn.GetComponent<Enemy>();
            SubscribeToEnemyDeath(newSpawnEnemy);
            newSpawnEnemy.target = player;
            aliveCount++;
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
        enemyStreams--;
    }

    void OnEnemyDeath(Transform enemyPosition)
    {
        aliveCount--;
    }
}
