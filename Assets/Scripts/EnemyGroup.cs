using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class EnemyGroup : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int rows = 3;
    public int columns = 6;
    public float spacing = 1.2f;

    public float speed = 2f;
    public float moveDownAmount = 0.5f;

    private int direction = 1;
    private BoxCollider2D boxCol;

    void Awake()
    {
        boxCol = GetComponent<BoxCollider2D>();
        boxCol.isTrigger = true; 
    }

    public void SpawnEnemies()
    {
        
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        float startX = -(columns - 1) * spacing * 0.5f;
        float startY = (rows - 1) * spacing * 0.5f;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector3 pos = new Vector3(startX + c * spacing, startY - r * spacing, 0);
                GameObject enemy = Instantiate(enemyPrefab, transform.position + pos, Quaternion.identity);
                enemy.transform.SetParent(transform);
                FindObjectOfType<EnemyManager>().RegisterEnemy();
            }
        }

        AdjustColliderSize();
    }



    void AdjustColliderSize()
    {
        float width = (columns - 1) * spacing + 1f;
        float height = (rows - 1) * spacing + 1f;

        boxCol.size = new Vector2(width, height);
        boxCol.offset = Vector2.zero; 
    }



    void Update()
    {
        transform.Translate(Vector2.right * speed * direction * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall"))
        {
            transform.position += Vector3.down * moveDownAmount;
            direction *= -1;
        }
    }
}