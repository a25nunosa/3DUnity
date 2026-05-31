using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    const int HITS_TO_DIE = 3;
    int hitCount = 0;

    private EnemySpawner spawner;

    void Start()
    {
        // Busca o spawner na escena
        spawner = FindObjectOfType<EnemySpawner>();
    }

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("bullet"))
        {
            hitCount++;
            Destroy(other.transform.root.gameObject);

            if (hitCount >= HITS_TO_DIE)
            {
                if (spawner != null)
                {
                    spawner.NotifyEnemyKilled();
                }

                Destroy(gameObject);
            }
        }
    }
}