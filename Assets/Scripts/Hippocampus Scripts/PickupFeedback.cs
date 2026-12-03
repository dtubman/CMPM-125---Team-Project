using UnityEngine;

//I used Claude to help make this script

public class PickupFeedback : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private ParticleSystem sparklePrefab;

    public void Play()
    {
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);

        if (sparklePrefab != null)
            Instantiate(sparklePrefab, transform.position, Quaternion.identity);
    }
}