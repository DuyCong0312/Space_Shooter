using Unity.VisualScripting;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 5f;

    private SpriteRenderer sr;
    protected Camera cam;
    private float fireTimer;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        fireTimer = fireRate / 2f;
    }

    private void Update()
    {
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (!InCamera()) return;

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    private bool InCamera()
    {
        Bounds bounds = sr.bounds;
        Vector3 min = cam.WorldToViewportPoint(bounds.min);
        Vector3 max = cam.WorldToViewportPoint(bounds.max);
        if (min.x >= 0 && max.x <= 1 && min.y >= 0 && max.y <= 1)
        {
            return true;
        }
        return false;
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
        if (enemyBullet != null)
        {
            enemyBullet.Init(this.gameObject, transform.up);
        }
    }
}
