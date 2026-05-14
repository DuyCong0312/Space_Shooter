using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int enemyHealth = 100; 
    [SerializeField] private GameObject powerupPrefab;
    [SerializeField, Range(0f, 1f)] private float dropChance = 0.07f;

    private FlashSprite flashSprite;
    private int currentHealth;

    private void Start()
    {
        currentHealth = enemyHealth;
        flashSprite = GetComponent<FlashSprite>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        flashSprite.Flash();
        if(currentHealth <= 0)
        {
            Dead();
        }
    }

    private void Dead()
    {
        GameManager.Instance.AddPoints(25);
        TrySpawnPowerup();
        Destroy(gameObject);
    }

    private void TrySpawnPowerup()
    {
        if (powerupPrefab == null) return;

        if (Random.value <= dropChance)
        {
            Instantiate(powerupPrefab, transform.position, Quaternion.identity);
        }
    }
}
