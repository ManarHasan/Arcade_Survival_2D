using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [HideInInspector] public GameObject target;
    [HideInInspector] public int health;
    [HideInInspector] public event Action<Transform> OneEnemyDeath;

    [SerializeField] EnemyConfig enemyConfig;

    [Header("Dodging Movement")]
    [SerializeField] private float dodgeDistance = 0.2f;
    [SerializeField] private float minStrafeRange = 0.5f;
    [SerializeField] private float maxStrafeRange = 1f;
    [SerializeField] private float frequencyOfStrafe;
    [Header("Attack")]
    [SerializeField] float attackBaseCooldown = 5f;
    [SerializeField] private float attackRange = 0.12f;
    [SerializeField] private float attackSpawnDistance = 0.1f;
    [SerializeField] private GameObject attackPrefab;
    private bool attacking = false;
    private Vector2 destination;
    private bool attackCooldownChecker = false;
    private float attackCooldown;
    private Vector2 direction;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        destination = target.transform.position;
        direction = (target.transform.position - transform.position).normalized;
        health = enemyConfig.health;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.MoveRotation(angle);
        if (health <= 0)
        {
            Die();
        }
        if (target && !attacking)
        {
            direction = (target.transform.position - transform.position).normalized;
            if (!attackCooldownChecker)
            {
                // stop within one meter of target then slash
                destination = new Vector2(target.transform.position.x, target.transform.position.y) - (direction * attackRange);
                if (Vector2.Distance(destination, transform.position) <= 0.1f)
                {
                    attacking = true;
                    Attack();
                }
                Move(destination);
            }
            // while slash cooldown walk right and left (to dodge bullets)
            if (attackCooldownChecker)
            {
                if (attackCooldown <= Time.time)
                {
                    attackCooldownChecker = false;
                }

                Vector2 sideways = new Vector2(-direction.y, direction.x);
                float phase = Time.time * frequencyOfStrafe;
                float radius = Mathf.Lerp(minStrafeRange, maxStrafeRange, (Mathf.Sin(Time.time) + 1) / 2);
                float sideOffset = Mathf.Sin(phase) * dodgeDistance;
                Vector2 orbitPoint = new Vector2(target.transform.position.x, target.transform.position.y) - direction * radius;
                Vector2 strafeTarget = orbitPoint + sideways * sideOffset;
                Move(strafeTarget);
            }
        }
    }

    void Move(Vector2 destination)
    {
        Vector2 nextPos = Vector2.MoveTowards(rb.position, destination, enemyConfig.speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPos);
    }

    void Attack()
    {
        Vector2 spawnPos = rb.position + direction * attackSpawnDistance;
        GameObject attack = Instantiate(attackPrefab, spawnPos, transform.rotation);
        attack.GetComponent<EnemyAttack>().target = target;
        attacking = false;
        attackCooldownChecker = true;
        attackCooldown = Time.time + attackBaseCooldown;
    }

    void Die()
    {
        OneEnemyDeath?.Invoke(this.transform);
        Destroy(gameObject);
    }
}
