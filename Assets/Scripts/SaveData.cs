using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int level;
    public Vector3 position;
    public Quaternion rotation;
    public InventoryItem[] inventory;
}
