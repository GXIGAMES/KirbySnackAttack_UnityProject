using UnityEngine;
using UnityEngine.InputSystem;

public class KirbyController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float flyForce = 7f;
    [SerializeField] private float maxVerticalSpeed = 8f;

    [Header("Ground")]
    [SerializeField] private float groundCheckDistance = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private PlayerControls controls;

    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        controls = new PlayerControls();

        controls.Gameplay.Fly.performed += OnFly;
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    private void Update()
    {
        CheckGround();

        HandleHorizontalMovement();
        HandleMouseDirection();
    }

    private void HandleHorizontalMovement()
    {
        float horizontalInput = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontalInput = -1f;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontalInput = 1f;
        }

        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    private void OnFly(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.CurrentState !=
            GameManager.GameState.Playing)
        {
            return;
        }

        Fly();
    }

    private void Fly()
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            flyForce
        );
    }

    private void CheckGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        isGrounded = hit.collider != null;
    }

    private void HandleMouseDirection()
    {
        Vector3 mousePosition =
            Camera.main.ScreenToWorldPoint(
                Mouse.current.position.ReadValue()
            );

        if (mousePosition.x < transform.position.x)
        {
            transform.localScale = new Vector3(
                -1f,
                1f,
                1f
            );
        }
        else
        {
            transform.localScale = new Vector3(
                1f,
                1f,
                1f
            );
        }
    }
}