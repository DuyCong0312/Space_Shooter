using UnityEngine;

public class Projectiles : MonoBehaviour
{
    [SerializeField] protected float timeExist = 2f;
    [SerializeField] protected int baseDamage = 25;
    [SerializeField] protected float baseSpeed = 10f;

    protected Rigidbody2D rb;
    protected GameObject owner;
    protected Vector2 direction;
    protected Vector3 viewPos;
    protected SpriteRenderer sr;
    protected Camera cam;

    public virtual void Init(GameObject owner, Vector2 direction)
    {
        this.owner = owner;
        this.direction = direction;
    }

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        ProjectileMove();
    }

    protected virtual void Update()
    {
        timeExist -= Time.deltaTime;
        WayToDestroy();
        OutCamera();
    }

    protected virtual void ProjectileMove()
    {
        rb.linearVelocity = direction * baseSpeed;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == owner) return;
    }

    protected virtual void WayToDestroy()
    {
        if (timeExist <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    protected virtual void OutCamera()
    {
        Bounds bounds = sr.bounds;
        Vector3 min = cam.WorldToViewportPoint(bounds.min);
        Vector3 max = cam.WorldToViewportPoint(bounds.max);
        if (min.x < 0 && max.x > 1 && min.y < 0 && max.y > 1)
        {
            Destroy(this.gameObject);
        }
    }
}
 