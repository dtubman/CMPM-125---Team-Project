using UnityEngine;
using UnityEngine.UI;

//I used Claude to help make this script

[RequireComponent(typeof(AudioSource))]
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    private void Start()
    {
        var buttons = FindObjectsByType<Button>(FindObjectsInactive.Include);
        foreach (var button in buttons)
            button.onClick.AddListener(PlayClick);
    }

    private void PlayClick()
    {
        if (clickSound != null)
            source.PlayOneShot(clickSound, volume);
    }
}