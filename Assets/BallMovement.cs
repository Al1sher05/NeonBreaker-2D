using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rigidbody;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBallMove();
    }

    void StartBallMove()
    {
        float xMove = 1;
        float yMove = 1;
        Vector2 direction = new Vector2(xMove, yMove) * speed;
        rigidbody.linearVelocity = direction;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
