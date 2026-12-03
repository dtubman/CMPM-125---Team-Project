using UnityEngine;

public class Oscillator : MonoBehaviour
{
    // Used Claude for the math for this part.
    public Vector3 axis = Vector3.forward;
    public float distance = 3f;
    public float cyclesPerSecond = 0.25f;
    [Range(0f, 2f)] public float hold = 0f;
    public float phase = 0f;
    Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        float wave = Mathf.Sin(Time.time * cyclesPerSecond * 2f * Mathf.PI + phase);
        wave = Mathf.Clamp(wave * (1f + hold), -1f, 1f);
        transform.localPosition = startPos + axis.normalized * wave * distance;
    }
}
