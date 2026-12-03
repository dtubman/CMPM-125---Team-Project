using UnityEngine;
using UnityEngine.Events;

public class memoryKeyPickup : MonoBehaviour
{
    [SerializeField] private GameObject[] doorToHide;
    public UnityEvent onTriggered; // hook the door's Open() here

    private bool used;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used)
        gameObject.SetActive(false);

        used = true;

        foreach (var door in doorToHide)
            door.SetActive(false);

        onTriggered?.Invoke();
    }
}
