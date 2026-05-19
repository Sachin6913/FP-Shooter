using Cinemachine;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFLash;
    [SerializeField] LayerMask interactionLayers;
    CinemachineImpulseSource impulseSource;
    AudioSource audioSource;

    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
        audioSource = GetComponent<AudioSource>();
    }

    public void Shoot(WeaponSO weaponSO)
    {
        RaycastHit hit;
        muzzleFLash.Play();
        impulseSource.GenerateImpulse();

        if (weaponSO.FiringSound != null)
        {
            if (weaponSO.IsAutomatic)
            {
                // Machine gun — loop the sound continuously
                if (!audioSource.isPlaying)
                {
                    audioSource.clip = weaponSO.FiringSound;
                    audioSource.loop = true;
                    audioSource.Play();
                }
            }
            else
            {
                // Pistol & Sniper — play once per shot, no loop
                audioSource.loop = false;
                audioSource.PlayOneShot(weaponSO.FiringSound);
            }
        }

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity, interactionLayers, QueryTriggerInteraction.Ignore))
        {
            Instantiate(weaponSO.HitVFXPrefab, hit.point, Quaternion.identity);
            EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
            enemyHealth?.TakeDamage(weaponSO.Damage);
        }
    }

    public void StopShooting()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.loop = false;
            audioSource.Stop();
        }
    }
}