using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float groundSpeed = 5f;
    public float airSpeed = 3f;
    public float jumpForce = 8f;

    private Rigidbody2D rb;
    private PlayerData playerData;
    private int groundContacts = 0;
    private float lastGroundTouch = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerData = PlayerData.Instance;
    }

    void Update()
    {
        if (playerData == null || Keyboard.current == null) return;

        bool holdingRight = Keyboard.current[playerData.keybindData.right].isPressed;
        bool holdingLeft = Keyboard.current[playerData.keybindData.left].isPressed;
        bool pressedJump = Keyboard.current[playerData.keybindData.up].wasPressedThisFrame;


        float currentSpeed = playerData.grounded ? groundSpeed : airSpeed;

        if (holdingRight && !holdingLeft)
        {
            rb.linearVelocityX = currentSpeed;
        }
        else if (holdingLeft && !holdingRight)
        {
            rb.linearVelocityX = -currentSpeed;
        }
        else
        {
            rb.linearVelocityX = 0f;
        }

        // 2. Jumping
        if (playerData.grounded && pressedJump)
        {
            rb.linearVelocityY = jumpForce;
            playerData.grounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            groundContacts++;
            playerData.grounded = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            
            groundContacts--;
            if (groundContacts <= 0)
            {
                groundContacts = 0;
                playerData.grounded = false;
            }
        }
    }
}
