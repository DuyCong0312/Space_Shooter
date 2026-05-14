using UnityEngine;
using UnityEngine.InputSystem;

public class SpaceShipShooting : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;

    private bool powerUp = false;
    private bool isFiring;
    private float fireTimer;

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

    private void Update()
    {
        isFiring = inputActions.Player.Fire.IsPressed();
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (!isFiring)
            return;

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        SpaceShipBullet shipBullet = bullet.GetComponent<SpaceShipBullet>();
        if (shipBullet != null )
        {
            shipBullet.Init(this.gameObject, transform.up);
        }

        if (powerUp)
        {
            bullet.transform.localScale = new Vector3(bullet.transform.localScale.x * 1.25f, bullet.transform.localScale.y * 1.25f, bullet.transform.localScale.z);
            if (shipBullet != null )
            {
                shipBullet.SetDamage(50);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Buff"))
        {
            powerUp = true;
            Destroy(collision.gameObject);
        }
    }
}
