using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject enemyBulletPrefab;
    public float minShootTime = 2f;
    public float maxShootTime = 5f;

    void Start()
    {
        Invoke(nameof(Shoot), Random.Range(minShootTime, maxShootTime));
    }

    void Shoot()
    {
        Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);

        // Schedule next shot
        Invoke(nameof(Shoot), Random.Range(minShootTime, maxShootTime));
    }
}
