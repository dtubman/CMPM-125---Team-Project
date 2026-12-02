using UnityEngine;

public class SaveTrigger : MonoBehaviour
{
    private bool used = false;
    private void OnTriggerEnter()
    {
        if (used) return;
        used = true;
        SaveManager.Instance.Save();
    }
}
