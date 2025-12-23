using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float leftBoundary = -8f;
    public float rightBoundary = 8f;

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal"); 
        transform.Translate(Vector2.right * moveInput * moveSpeed * Time.deltaTime);

        
        float clampedX = Mathf.Clamp(transform.position.x, leftBoundary, rightBoundary);
        transform.position = new Vector2(clampedX, transform.position.y);
    }
}