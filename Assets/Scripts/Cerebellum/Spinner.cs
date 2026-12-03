using UnityEngine;

public class Spinner : MonoBehaviour
{
    // Used Claude for the update.
    public float degreesPerSecond = 40f;
    public Vector3 axis = Vector3.up;
    public float pushStrength = 1.5f;

    CharacterController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Quaternion before = transform.rotation;
        transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);

        if (player != null)
        {
            Quaternion spinThisFrame = transform.rotation * Quaternion.Inverse(before);
            Vector3 offset = player.transform.position - transform.position;
            Vector3 wallMove = spinThisFrame * offset - offset;
            wallMove.y = 0f;

            Vector3 towardPlayer = transform.right * Mathf.Sign(Vector3.Dot(offset, transform.right));
            if (Vector3.Dot(wallMove, towardPlayer) > 0f)
                player.Move(wallMove * pushStrength);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            player = other.GetComponent<CharacterController>();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) player = null;
    }
}
