using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    private Rigidbody2D rb;
    [SerializeField] private int damage = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = speed * transform.right;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.layer == GameLayers.Wall)
        {
            Destroy(this.gameObject);
        }
        if (collision.gameObject.layer == GameLayers.Enemy)
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            enemy.health -= damage;
            Destroy(this.gameObject);
        }
    }
}
