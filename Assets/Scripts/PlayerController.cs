using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public int targetScore = 1000;
    public int currentScore = 0;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private bool hasWon = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float h = Keyboard.current.dKey.value - Keyboard.current.aKey.value;
        float v = Keyboard.current.wKey.value - Keyboard.current.sKey.value;

        moveDirection = new Vector2(h, v).normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDirection * speed * Time.fixedDeltaTime);
    }

    public void AddScore(int score)
    {
        // i added a log for th current score for easy following the game
        currentScore += score;
        Debug.Log("Score: " + currentScore);

        if (!hasWon && currentScore >= targetScore)
        {
            hasWon = true;
            Debug.Log("you won");
        }
    }
}
