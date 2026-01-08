using UnityEngine;

[CreateAssetMenu(
  fileName = "WaveConfig",
  menuName = "Wave Config"
)]
public class WaveConfig : ScriptableObject
{
  [Header("Wave Settings")]
  public float timeBeforeWaveStarts = 2f;

  [Header("Enemies in this wave")]
  public EnemySpawnData[] enemies;
}