using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rigidbody;
    public float boundary;

    void Update()
    {
        float xMove = Input.GetAxisRaw("Horizontal");
        rigidbody.linearVelocity = new Vector2(xMove * speed, 0);

        float clampedX = Mathf.Clamp(transform.position.x, -boundary, boundary);
        transform.position = new Vector2(clampedX, transform.position.y);
    }
}