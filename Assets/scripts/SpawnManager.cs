using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public float Range = 10.0f;
    public int enemyCount;
    public int waveNumber = 1;
    public GameObject enemyPrefab;
    public GameObject PowerupPrefab;
    // Start is called before the first frame update
    void Start()
    {
        SpawnEnemyWave(waveNumber);
        Instantiate(PowerupPrefab, RandomSpawnPosition(), PowerupPrefab.transform.rotation);

    }

    // Update is called once per frame
    void Update()
    {
        //find the number of the enemy and if the number of the enemies is 0 it will spawn a new wave
        enemyCount = FindObjectsOfType<Enemy>().Length;
        if (enemyCount == -0)
        {
            //increase the enemies number by 1 after each wave
            waveNumber++;
            SpawnEnemyWave(waveNumber);
            //spawn a powerup in each wave
            Instantiate(PowerupPrefab, RandomSpawnPosition(), PowerupPrefab.transform.rotation);
        }
    }

     //fucntion to spawn enemies
    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, RandomSpawnPosition(), enemyPrefab.transform.rotation);

        }

    }
    //function to generate a random position
    private Vector3 RandomSpawnPosition()
    {
        float xRange = Random.Range(-Range, Range);
        float zRange = Random.Range(-Range, Range);
        Vector3 randomPos = new Vector3(xRange, 0, zRange);
        return randomPos;
    }
}
