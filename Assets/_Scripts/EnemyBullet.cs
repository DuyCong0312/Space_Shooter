using UnityEngine;

public class EnemyBullet : Projectiles
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == owner) return;

        if (collision.gameObject.CompareTag("Ship"))
        {
            SpaceShipHealth spaceShipHealth = collision.GetComponentInParent<SpaceShipHealth>();
            if (spaceShipHealth != null)
            {
                spaceShipHealth.TakeDamage(spaceShipHealth.amountHealth / 3);
            }
            Destroy(this.gameObject);
        }
    }
}
