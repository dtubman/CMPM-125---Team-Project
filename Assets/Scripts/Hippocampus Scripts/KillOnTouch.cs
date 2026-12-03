using UnityEngine;

//I used Claude to help make this script

public class KillOnTouch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<Player>();
        if (player != null)
        {
            player.Die();
        }
    }
}