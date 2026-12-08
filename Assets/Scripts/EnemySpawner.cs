using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Enemy[] enemyPrefabs;
    public Transform spawnPoint;
    
    public Transform playerTransform;
    public Player playerScript;
    public CombatUI combatUI;

    void Start()
    {
        SpawnRandomEnemy();
    }

    public void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("EnemySpawner: enemyPrefabs array is empty.");
            return;
        }

        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        Enemy chosenPrefab = enemyPrefabs[randomIndex];

        if (chosenPrefab == null)
        {
            Debug.LogWarning("EnemySpawner: chosen enemy prefab is null.");
            return;
        }

        Vector3 targetPosition = spawnPoint != null ? spawnPoint.position : transform.position;
        Enemy spawnedEnemy = Instantiate(chosenPrefab, targetPosition, Quaternion.identity);
        
        if (playerTransform != null)
        {
            spawnedEnemy.player = playerTransform;
        }

        Health spawnedHealth = spawnedEnemy.GetComponent<Health>();
        
        if (playerScript != null && spawnedHealth != null)
        {
            playerScript.enemyHealth = spawnedHealth;
        }
        
        if (combatUI != null && spawnedHealth != null)
        {
            combatUI.enemyhealth = spawnedHealth;
        }
    }
}
