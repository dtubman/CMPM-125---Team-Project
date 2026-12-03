using UnityEngine;

//I used Claude to help make this script

public class doubleJumpPickup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<Player>();
        if (player == null) return;

        player.UnlockDoubleJump();
        if (TryGetComponent(out PickupFeedback feedback))
        feedback.Play();
        Destroy(gameObject);
    }
}
