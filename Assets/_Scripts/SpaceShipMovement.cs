using UnityEngine;
using UnityEngine.InputSystem;

public class SpaceShipMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 movement;

    private Vector2 minBounds;
    private Vector2 maxBounds;

    private float halfWidth;
    private float halfHeight;

    private InputSystemActions inputActions;

    private void Awake()
    {
        inputActions = new InputSystemActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Camera cam = Camera.main;

        minBounds = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        maxBounds = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            halfWidth = sr.bounds.extents.x;
            halfHeight = sr.bounds.extents.y;
        }
    }

    private void Update()
    {
        movement = inputActions.Player.Move.ReadValue<Vector2>();
        rb.linearVelocity = movement * moveSpeed;

        ClampPosition();
    }

    private void ClampPosition()
    {
        float clampedX = Mathf.Clamp(transform.position.x, minBounds.x + halfWidth, maxBounds.x - halfWidth);

        float clampedY = Mathf.Clamp(transform.position.y, minBounds.y + halfHeight, maxBounds.y - halfHeight);
        
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
