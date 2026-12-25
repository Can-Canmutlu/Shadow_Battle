using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float jumpForce = 6f;
    public LayerMask groundLayer;
    
    
    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Animator animator;
    
    
    private float horizontal;
    private bool jumpRequested;
    
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }


    private void Update()
    {
        horizontal = 0f;


        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontal = -1f;
        }


        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontal = 1f;
        }
        

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }


        animator.SetBool("Running", horizontal != 0f);
        animator.SetBool("Grounded", playerCollider.IsTouchingLayers(groundLayer));


        if (horizontal != 0f)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x) * horizontal,
                transform.localScale.y,
                transform.localScale.z
                );
        }
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rb.linearVelocity.y
            );


        if (jumpRequested &&
            playerCollider.IsTouchingLayers(groundLayer))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
                );
        }


        jumpRequested = false;
    }
}