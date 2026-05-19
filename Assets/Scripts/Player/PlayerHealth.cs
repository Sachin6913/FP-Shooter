using Cinemachine;
using UnityEngine.UI;
using UnityEngine;
using StarterAssets;

public class PlayerHealth : MonoBehaviour
{
    [Range(1, 10)]
    [SerializeField] int startingHealth = 5;
    [SerializeField] CinemachineVirtualCamera deathVirtualCamera;
    [SerializeField] Transform weaponCamera;
    [SerializeField] Image[] shieldBars;
    [SerializeField] GameObject gameOverContainer;
    int currentHealth;
    int gameOverVirtualCameraPriority = 20;
    [SerializeField] AudioClip gameOverSound;
    [SerializeField] AudioSource audioSource;
    void Awake()
    {
        currentHealth = startingHealth;
        AdjustShieldUI();
    }
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        AdjustShieldUI();
        
        if (currentHealth <= 0)
        {
            PlayerGameOver();
        }
    }

    void PlayerGameOver()
    {
        weaponCamera.parent = null;
        deathVirtualCamera.Priority = gameOverVirtualCameraPriority;
        gameOverContainer.SetActive(true);
        
         // Play Game Over sound
       if (gameOverSound != null && audioSource != null)
       {
           audioSource.PlayOneShot(gameOverSound);
       }

       StarterAssetsInputs starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>();
       starterAssetsInputs.SetCursorState(false);

        // Delay destroying the player object to let the sound play
        Destroy(this.gameObject, 2f); // Adjust delay if needed
    }

    void AdjustShieldUI()
    {
        for (int i = 0; i < shieldBars.Length; i++)
        {
            if (i < currentHealth)
            {
                shieldBars[i].gameObject.SetActive(true);
            }
            else
            {
                shieldBars[i].gameObject.SetActive(false);
            }
        }

    }
     
}
