using UnityEngine;

//I used Claude to help make this script

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<Player>();
        if (player == null) return;

        player.SetCheckpoint(spawnPoint != null ? spawnPoint.position : transform.position);
    }
}