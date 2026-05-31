using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;  // Prefab do inimigo
    [SerializeField] private Transform spawnPoint;    // Lugar onde aparece
    [SerializeField] private int maxEnemies = 10;     // Máximo de zombies activos
    [SerializeField] private int initialSpawn = 10;   // Cantidade inicial de zombies
    [SerializeField] private float spawnRadius = 3f;  // Radio de aparecemento ao redor do spawner

    private int currentEnemyCount;

    public void SpawnEnemy()
    {
        if (enemyPrefab == null || currentEnemyCount >= maxEnemies)
            return;

        Vector3 position = GetSpawnPosition();
        Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
        GameObject enemy = Instantiate(enemyPrefab, position, rotation);

        currentEnemyCount++;

        EnemyDamage damage = enemy.GetComponent<EnemyDamage>();
        if (damage != null)
        {
            damage.SetSpawner(this);
        }
    }

    void Start()
    {
        currentEnemyCount = 0;
        int spawnCount = Mathf.Clamp(initialSpawn, 1, maxEnemies);

        for (int i = 0; i < spawnCount; i++)
        {
            SpawnEnemy();
        }
    }

    public void NotifyEnemyKilled()
    {
        currentEnemyCount = Mathf.Max(0, currentEnemyCount - 1);

        if (currentEnemyCount < maxEnemies)
        {
            SpawnEnemy();
        }
    }

    private Vector3 GetSpawnPosition()
    {
        Vector3 center = spawnPoint != null ? spawnPoint.position : transform.position;
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
        return center + offset;
    }
}