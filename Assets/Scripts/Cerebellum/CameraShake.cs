using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // Used Claude for the camera shake.
    public float strength = 0.7f;
    public bool shaking = false;
    private Quaternion offset = Quaternion.identity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        transform.localRotation *= Quaternion.Inverse(offset);

        if (shaking)
            offset = Quaternion.Euler(Random.insideUnitSphere * strength);
        else
            offset = Quaternion.identity;

        transform.localRotation *= offset;
    }
}
