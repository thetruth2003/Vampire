using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject sword;
    public GameObject archer;
    public GameObject boss;
    [Header("Spawn Settings")]
    public float spawnInterval = 3f;
    public float minX = -3f;
    public float maxX = 3f;
    public float minY = -3f;
    public float maxY = 3f;
    [Header("References")]
    public player playerRef;
    private bool bossSpawned = false;

    void Start()
    {
        if (playerRef == null)
            playerRef = FindObjectOfType<player>();

        InvokeRepeating(nameof(SpawnByLevel), 0f, spawnInterval);
    }

    void SpawnByLevel()
    {
        if (playerRef == null) return;
        int level = playerRef.currentLevel;
        if (level >= 1)
        {
            SpawnEnemy(sword);
        }

        if (level >= 2)
        {
            SpawnEnemy(archer);
        }

        if (level >= 3 && !bossSpawned)
        {
            SpawnEnemy(boss);
            bossSpawned = true;
            Debug.Log("Boss spawned!");
        }
    }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        if (enemyPrefab == null) return;

        Vector3 spawnPoint = new Vector3(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY),
            0f
        );

        Instantiate(enemyPrefab, spawnPoint, Quaternion.identity);
    }
    
    public void ResetSpawner()
    {
        bossSpawned = false;
    }
}