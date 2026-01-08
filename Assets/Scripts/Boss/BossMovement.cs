using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
class BossMovement : MonoBehaviour
{
  // positions = 4 points on the map
  // choses 1 of the 2 adjacent positions randomly
  // moves there fast
  // fires 1 of 2 attack types randomly
  [SerializeField] private EnemyConfig enemyConfig;
  private readonly Dictionary<string, Vector2> coordinates = new()
  {
    ["top"] = new Vector2(0, -3.6f),
    ["right"] = new Vector2(.7f, -4f),
    ["bottom"] = new Vector2(0, -4.33f),
    ["left"] = new Vector2(-0.7f, -4f),
  };

  private readonly string[] verticalPosOptions = { "right", "left" };
  private readonly string[] horizontalPosOptions = { "top", "bottom" };
  private string currentPos;
  private Rigidbody2D rb;
  private CircleCollider2D cc;
  private bool attackReady;
  private bool isMoving = false;
  private readonly float entrySpeed = 0.2f;
  private bool isImmune;
  private Vector2 destination;
  private bool checkMovement;
  private string destinationPosition;

  void Start()
  {
    rb = GetComponent<Rigidbody2D>();
    cc = GetComponent<CircleCollider2D>();
    attackReady = false;
    isMoving = false;
    checkMovement = false;
    cc.enabled = false;
    isImmune = true;
    currentPos = "top";
    destination = coordinates[currentPos];
  }

  void SpawnMove()
  {
    Vector2 destination = coordinates[currentPos];
    Vector2 nextPos = Vector2.MoveTowards(rb.position, destination, entrySpeed * Time.fixedDeltaTime);
    rb.MovePosition(nextPos);
  }

  void EndSpawn()
  {
    isImmune = false;
    attackReady = true;
    cc.enabled = true;
    isMoving = false;
  }

  void FixedUpdate()
  {
    if (isImmune)
    {
      SpawnMove();
      if (Vector2.Distance(rb.position, destination) <= 0.001f)
      {
        EndSpawn();
      }
    }
    if (attackReady)
    {
      StartCoroutine(Attack());
    }
    else if (isMoving)
    {
      if (checkMovement)
      {
        CheckMovement();
      }
      else
      {
        Vector2 nextPos = Vector2.MoveTowards(rb.position, destination, enemyConfig.speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPos);

        if (Vector2.Distance(rb.position, destination) <= 0.001f)
        {
          currentPos = destinationPosition;
          isMoving = false;
          attackReady = true;
        }
      }
    }
  }

  IEnumerator Attack()
  {
    attackReady = false;
    yield return new WaitForSeconds(5f);
    isMoving = true;
    checkMovement = true;
  }

  void CheckMovement()
  {
    int randomNum = Random.Range(0, 2);

    if (currentPos == "top" || currentPos == "bottom")
    {
      destinationPosition = verticalPosOptions[randomNum];
      destination = coordinates[destinationPosition];
    }

    if (currentPos == "right" || currentPos == "left")
    {
      destinationPosition = horizontalPosOptions[randomNum];
      destination = coordinates[destinationPosition];
    }
    checkMovement = false;
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    if (isImmune)
    {
      return;
    }
  }
}