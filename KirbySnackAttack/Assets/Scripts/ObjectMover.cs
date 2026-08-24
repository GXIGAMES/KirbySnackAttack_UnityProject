using UnityEngine;

public class ObjectMover : MonoBehaviour
{
    private Rigidbody2D rb;

    private float horizontalSpeed;
    private float verticalSpeed;

    private bool initialized;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(
        float direction,
        float horizontalForce,
        float verticalForce)
    {
        horizontalSpeed =
            direction * horizontalForce;

        verticalSpeed =
            verticalForce;

        rb.linearVelocity = new Vector2(
            horizontalSpeed,
            verticalSpeed
        );

        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (transform.position.x < -12f ||
            transform.position.x > 12f ||
            transform.position.y < -7f)
        {
            Destroy(gameObject);
        }
    }
}