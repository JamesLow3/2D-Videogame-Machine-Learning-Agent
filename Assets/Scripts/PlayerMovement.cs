using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 0.5f;

    private Animator anim;

    private Rigidbody2D rb;

    private SpriteRenderer sr;

    public GameObject attackPoint;

    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        rb = gameObject.GetComponent<Rigidbody2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
    }
    void FixedUpdate()
    {

        // Movement along the side
        float horizontalInput = Input.GetAxis("Horizontal");

        // Movement 
        float verticalInput = Input.GetAxis("Vertical");

        //Vector3 movement = new Vector2(horizontalInput, verticalInput) * moveSpeed * Time.deltaTime;
        //transform.Translate(movement);
        Vector2 movement = new Vector2(horizontalInput, verticalInput).normalized * moveSpeed;
        Vector2 newPos = rb.position + movement * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        bool isMoving = Mathf.Abs(horizontalInput) > 0.01f;
        anim.SetBool("isMoving", isMoving);

        // Keep Running if going up or down
        if (verticalInput != 0)
        {
            anim.SetBool("isMoving", true);
        }

        // Get the Velocity to flip the sprite
        if (horizontalInput < 0)
        {
            sr.flipX = true;

            // Make sure to flip the Attack Point
            attackPoint.transform.localPosition = new Vector2(-0.494f, 0.035f);
        }
        else if (horizontalInput > 0)
        {
            sr.flipX = false;
            attackPoint.transform.localPosition = new Vector2(0.416f, 0.035f);
        }
    }
}
