using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    FirstPersonController player;
    NavMeshAgent agent;
    GameManager gameManager; // Reference to GameManager
    const string PLAYER_STRING = "Player";

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        gameManager = FindFirstObjectByType<GameManager>(); // Find the GameManager in the scene
    }

    void Start()
    {
        player = FindFirstObjectByType<FirstPersonController>();
       
    }

    void Update()
    {
        if (!player) return;

        agent.SetDestination(player.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_STRING))
        {
            EnemyHealth enemyHealth = GetComponent<EnemyHealth>();
            enemyHealth.SelfDestruct();

            if (gameManager != null)
            {
                gameManager.AdjustEnemiesLeft(-1); // Decrease count when enemy is destroyed
            }
        }
    }
}
