using UnityEngine;

//I used Claude to help make this script

[RequireComponent(typeof(AudioSource))]
public class CubeHum : MonoBehaviour
{
    [SerializeField] private AudioClip humSound;
    [SerializeField] private float minInterval = 3f;
    [SerializeField] private float maxInterval = 8f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.6f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;
    }

    private System.Collections.IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

            if (humSound != null)
            {
                source.pitch = Random.Range(pitchRange.x, pitchRange.y);
                source.PlayOneShot(humSound, volume);
            }
        }
    }
}