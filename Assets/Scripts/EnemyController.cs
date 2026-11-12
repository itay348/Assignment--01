using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public GameObject player;

    public float speed = 3f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (player == null) return;

        Vector3 direction = player.transform.position - transform.position;
        moveDirection = new Vector2(direction.x, direction.y).normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDirection * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("you lose");
        }
    }
}
