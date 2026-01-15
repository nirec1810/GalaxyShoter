using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{   
    [SerializeField]
    private GameObject enemyShipPrefab;
    [SerializeField]
    private GameObject[] powerups;

    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        StartCoroutine(EnemySpawnRoutine());
        StartCoroutine(PowerupSpawnRoutine());
    }

    public void StartSpawnRoutine()
    {
        StartCoroutine(EnemySpawnRoutine());
        StartCoroutine(PowerupSpawnRoutine());
    }
    IEnumerator EnemySpawnRoutine()
    {
        while (gameManager.gameOver == false)
        {
            Instantiate(enemyShipPrefab, new Vector3(Random.Range(-7f,7f),7,0), Quaternion.identity);
            yield return new WaitForSeconds(4.0f);
        }
    }

    IEnumerator PowerupSpawnRoutine()
    {
        while (gameManager.gameOver == false)
        {
            int randomPowerup = Random.Range(0,3);
            Instantiate(powerups[randomPowerup], new Vector3(Random.Range(-7f,7f),7,0), Quaternion.identity);
            yield return new WaitForSeconds(5.0f);
        }
    }
}
