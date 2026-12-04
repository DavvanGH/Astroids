using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class AsteroidSpawner : MonoBehaviour
{
    
    [SerializeField] List<GameObject> Asteroids;
    [SerializeField] List<Transform> AsteroidsSpawnPos;
    [SerializeField] float spawnDelay;

    void Start()
    {
        StartCoroutine(SpawnAsteroid());
    }

    IEnumerator SpawnAsteroid()
    {
        yield return new WaitForSeconds(spawnDelay);
        Instantiate(Asteroids[Random.Range(0, Asteroids.Count)], AsteroidsSpawnPos[Random.Range(0, AsteroidsSpawnPos.Count)].position, Quaternion.identity);
        StartCoroutine(SpawnAsteroid());
    }
}
