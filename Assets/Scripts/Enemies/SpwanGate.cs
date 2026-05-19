using System.Collections;
using UnityEngine;

public class SpwanGate : MonoBehaviour
{
    [SerializeField] GameObject robotPrefab;
    [SerializeField] float spawnTime = 5f;
    [SerializeField] Transform spawnPoint;
    PlayerHealth player;
    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
        StartCoroutine(SpwanRoutine());
    }
    IEnumerator SpwanRoutine()
    {
        while (player)
        {
           Instantiate(robotPrefab, spawnPoint.position, transform.rotation);
           yield return new WaitForSeconds(spawnTime);
        }
    }

    
}
