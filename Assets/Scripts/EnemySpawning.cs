using System.Collections;
using UnityEngine;

public class EnemySpawning : MonoBehaviour
{
    [SerializeField] private GameObject[] allEnemies;

    private float timeBetweenSpawns = 3.25f;
    [HideInInspector] public int enemyCount;

    private int startEnemiesToSpawnBase = 7;
    private int startEnemiesToSpawn;

    private int enemiesPerBurstBase = 4;
    private int enemiesPerBurst;

    private bool startEnemiesSpawned = false;
    [SerializeField] private Transform enemyParent;
    public GameObject player;
    [SerializeField] private AudioClip enemySpawn;

    private void Start()
    {
        //Set variables
        startEnemiesToSpawn = startEnemiesToSpawnBase + ((GameManagerGeneral.currentRound - 1) / 2);
        enemiesPerBurst = enemiesPerBurstBase + ((GameManagerGeneral.currentRound - 1) / 2);

        //Functions and coroutines
        StartCoroutine(WaitToSpawnEnemies());
    }

    private IEnumerator WaitToSpawnEnemies()
    {
        if (!startEnemiesSpawned) { yield return new WaitForSeconds(timeBetweenSpawns / 2); }
        else { yield return new WaitForSeconds(timeBetweenSpawns); }
        StartCoroutine(SpawnEnemies());
        StartCoroutine(WaitToSpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        float timeBetweenSpawns = 0.1f;

        int enemiesThisBurst = enemiesPerBurst;
        if (!startEnemiesSpawned)
        {
            enemiesThisBurst = startEnemiesToSpawn;
            startEnemiesSpawned = true;
        }

        for (int i = 0; i < enemiesThisBurst; i++)
        {
            GameObject enemyToSpawn = allEnemies[Random.Range(0, allEnemies.Length)];

            Vector3 positionToSpawn;
            float minimumDistanceFromPlayer = 5.5f;
            do { positionToSpawn = new Vector3(Random.Range(-5.5f, 5.5f), Random.Range(-4f, 4f), 0); }
            while (Vector3.Distance(player.transform.position, positionToSpawn) < minimumDistanceFromPlayer);

            var newEnemy = Instantiate(enemyToSpawn, positionToSpawn, transform.rotation, enemyParent);
            newEnemy.GetComponent<EnemyGeneral>().Initialise(player, GetComponent<GameManagerGeneral>(), this);
            enemyCount += 1;
            SoundEffectManager.instance.PlaySoundEffect(enemySpawn, 0.75f);
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}