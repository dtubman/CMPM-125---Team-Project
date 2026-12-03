using UnityEngine;
using UnityEngine.Events;

//I used Claude to help make this script

public class memoryKeyPickup : MonoBehaviour
{
    [SerializeField] private GameObject[] doorToHide;
    public UnityEvent onTriggered;

    private bool used;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (other.GetComponentInParent<Player>() == null) return;

        used = true;

        if (TryGetComponent(out PickupFeedback feedback))
            feedback.Play();

        foreach (var door in doorToHide)
            door.SetActive(false);

        onTriggered?.Invoke();

        gameObject.SetActive(false);
    }
}
