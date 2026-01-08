using UnityEngine;

[CreateAssetMenu(
  fileName = "EnemyConfig",
  menuName = "Enemy Config"
)]
public class EnemyConfig : ScriptableObject
{
  public EnemyType enemyType;
  public int health = 5;
  public int damage = 1;
  public float speed = 1;
}