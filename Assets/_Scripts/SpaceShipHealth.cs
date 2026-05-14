using UnityEngine;

public class SpaceShipHealth : MonoBehaviour
{
    public int amountHealth = 100;
    private SpaceShipState state;
    private int currentHealth;
    private int getHitCounts = 0;

    private void Start()
    {
        currentHealth = amountHealth - 1;
        state = GetComponent<SpaceShipState>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        getHitCounts++;
        GameManager.Instance.HeartToggle(getHitCounts - 1);
        GameManager.Instance.Refresh();
        state.SetState(SpaceShipState.State.Recovery);
        if (currentHealth <= 0)
        {
            Dead();
        }
    }

    private void Dead()
    {
        GameManager.Instance.GameOver();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyShip"))
        {
            TakeDamage(amountHealth / 3);
        }
    }
}
