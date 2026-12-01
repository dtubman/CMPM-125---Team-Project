using UnityEngine;

public class InvertControlsZone : MonoBehaviour
{
    public Camera cameraLook;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player>().invertControls = true;
            cameraLook.invertMouse = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player>().invertControls = false;
            cameraLook.invertMouse = false;
        }
    }
}
