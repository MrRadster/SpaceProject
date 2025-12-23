using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public GameObject enemyGroupPrefab;
    public Transform spawnPoint;

    private GameObject currentGroup;
    private int waveNumber = 0;
    private int enemiesAlive = 0;

    void Start()
    {
        SpawnWave();
    }

    public void RegisterEnemy()
    {
        enemiesAlive++;
    }

    public void EnemyKilled()
    {
        enemiesAlive--;

        if (enemiesAlive <= 0)
        {
            Invoke(nameof(SpawnWave), 1f); 
        }
    }

    void SpawnWave()
    {
        waveNumber++;

        currentGroup = Instantiate(enemyGroupPrefab, spawnPoint.position, Quaternion.identity);

        EnemyGroup groupScript = currentGroup.GetComponent<EnemyGroup>();
        groupScript.rows = 3 + waveNumber;
        groupScript.columns = 6;
        groupScript.speed = 1.5f + (waveNumber * 0.4f);

        groupScript.SpawnEnemies(); 
    }
}