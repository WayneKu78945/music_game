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

    public double hitTime;
    public MusicManager musicManager;

    public Vector2 targetPosition;

    private Rigidbody2D rb;
    private Vector2 moveVector;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.interpolation = RigidbodyInterpolation2D.None;

        switch (moveDirection)
        {
            case Direction.Up:
                moveVector = Vector2.up;
                break;

            case Direction.Down:
                moveVector = Vector2.down;
                break;

            case Direction.Left:
                moveVector = Vector2.left;
                break;

            case Direction.Right:
                moveVector = Vector2.right;
                break;
        }
        // Debug.Log(
        // "SongTime: " + musicManager.SongTime +
        // " | HitTime: " + hitTime +
        // " | Speed: " + speed +
        // " | MoveVector: " + moveVector +
        // " | Target: " + targetPosition
        // );
        UpdatePosition();

    }

    // Update is called once per frame
    void Update()
    {
        UpdatePosition();
    }

    void UpdatePosition()
    {
        double offset = musicManager.SongTime - hitTime;

        rb.position = targetPosition + moveVector * (float)offset * speed;
    }
}
