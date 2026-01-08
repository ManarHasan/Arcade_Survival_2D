using UnityEngine;

[System.Serializable]
public class EnemySpawnData
{
  public GameObject enemyPrefab;
  public int count = 1;
  public float timeBetweenSpawns = 0.5f;
  public float timeBeforeFirstSpawn = 0.5f;
}