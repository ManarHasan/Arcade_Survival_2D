using UnityEngine;

[CreateAssetMenu(
  fileName = "PlayerHealthConfig",
  menuName = "PlayerHealth Config"
)]
public class PlayerHealth : ScriptableObject
{
  public int health = 100;
}