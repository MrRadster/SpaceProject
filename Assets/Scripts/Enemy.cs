using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 1; 

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        var manager = FindFirstObjectByType<EnemyManager>();
        if (manager != null)
            manager.EnemyKilled();

        Destroy(gameObject);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("PlayerBullet"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject); 
        }
    }
}