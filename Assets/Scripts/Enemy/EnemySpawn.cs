using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;

    public int maxEnemies = 15;
    public Transform[] spawnPoints;

    public Transform patrolPoint1;
    public Transform patrolPoint2;
    public Transform patrolPoint3;
    public Transform patrolPoint4;

    public float spawnDelay = 3f;

    private int totalPatrolEnemies = 0;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnDelay)
        {
            if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxEnemies)
            {
                SpawnEnemy();
            }

            timer = 0;
        }
    }

    void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoints[randomIndex].position,
            Quaternion.identity);

        EnemyAi ai = enemy.GetComponent<EnemyAi>();

        if (ai == null)
        {
            Debug.LogError("EnemyAi script missing on prefab!");
            return;
        }

        if (totalPatrolEnemies < 4)
        {
            ai.canPatrol = true;
            totalPatrolEnemies++;

            ai.patrolPoints = new Transform[2];

            if (randomIndex == 0 || randomIndex == 1)
            {
                ai.patrolPoints[0] = patrolPoint1;
                ai.patrolPoints[1] = patrolPoint2;
            }
            else
            {
                ai.patrolPoints[0] = patrolPoint3;
                ai.patrolPoints[1] = patrolPoint4;
            }
        }
        else
        {
            ai.canPatrol = false;
            ai.patrolPoints = new Transform[0];
        }
    }
}