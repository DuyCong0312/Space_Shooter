using UnityEngine;

public class SpaceShipBullet : Projectiles
{
    private int damage;

    protected override void Start()
    {
        base.Start();
        if(damage <= 0)
        {
            damage = baseDamage;
        }
    }

    public void SetDamage(int damage)
    {
        this.damage = damage;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == owner) return;

        if (collision.gameObject.CompareTag("EnemyShip"))
        {
            EnemyHealth enemyHealth = collision.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(this.gameObject);
        }
    }

}
