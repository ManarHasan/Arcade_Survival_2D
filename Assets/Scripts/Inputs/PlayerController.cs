using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpawnDistance = 0.6f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 lastLookDir = Vector2.right;
    private bool attackInput;
    public PlayerHealth playerHealth;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        attackInput = false;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        if (moveInput.sqrMagnitude > 0.001f)
        {
            lastLookDir = moveInput.normalized;
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            attackInput = context.ReadValueAsButton();
        }
    }

    void Attack()
    {
        Vector2 spawnPos = rb.position + lastLookDir * bulletSpawnDistance;
        GameObject newBullet = Instantiate(bullet, spawnPos, transform.rotation);
        newBullet.transform.right = lastLookDir;
        attackInput = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (attackInput)
        {
            Attack();
        }
    }

    void FixedUpdate()
    {
        Vector2 move = new Vector2(moveInput.x, moveInput.y);
        rb.linearVelocity = move * speed;
        bool isMoving = moveInput.sqrMagnitude > 0.001f;
        animator.speed = isMoving ? 1f : 0f;
        if (isMoving)
        {
            float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
            rb.MoveRotation(angle);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == GameLayers.Wall)
        {
            rb.linearVelocity = new Vector2(0, 0);
        }
    }
}
