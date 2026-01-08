using UnityEngine;

[CreateAssetMenu(
  fileName = "AttackConfig",
  menuName = "Attack Config"
)]
public class AttackConfig : ScriptableObject
{
  public EnemyType enemyType;
  public int damage = 1;
}