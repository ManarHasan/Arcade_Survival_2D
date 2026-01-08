using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAttack : MonoBehaviour
{
  [HideInInspector] public GameObject target;
  [SerializeField] private AttackConfig attackConfig;
  [SerializeField] private float speed = 2f;
  private Rigidbody2D rb;
  private Animator animator;

  void Start()
  {
    rb = GetComponent<Rigidbody2D>();
    animator = GetComponent<Animator>();
  }

  void FixedUpdate()
  {
    if (attackConfig.enemyType == EnemyType.Melee)
    {
      MeleeAttack();
    }
    if (attackConfig.enemyType == EnemyType.Ranged)
    {
      RangedAttack();
    }
  }

  void MeleeAttack()
  {
    float length = animator.GetCurrentAnimatorStateInfo(0).length;
    Destroy(this.gameObject, length);
  }

  void RangedAttack()
  {
    rb.linearVelocity = speed * transform.right;
  }
  void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.layer == target.gameObject.layer)
    {
      target.GetComponent<PlayerController>().playerHealth.health -= attackConfig.damage;
    }
    if (collision.gameObject.layer == GameLayers.Wall)
    {
      Destroy(this.gameObject);
    }
  }
}