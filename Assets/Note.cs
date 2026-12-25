using UnityEngine;

public class Note : MonoBehaviour
{
        public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public Direction moveDirection = Direction.Down;
    public float speed = 2f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        switch (moveDirection)
        {
            case Direction.Up:
                rb.linearVelocity = Vector2.up * speed;
                break;

            case Direction.Down:
                rb.linearVelocity = Vector2.down * speed;
                break;

            case Direction.Left:
                rb.linearVelocity = Vector2.left * speed;
                break;

            case Direction.Right:
                rb.linearVelocity = Vector2.right * speed;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
