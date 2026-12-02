using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    private GameObject player;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(this);
        DontDestroyOnLoad(this);
        player = GameObject.Find("Player");
    }
    public void Save()
    {
        SaveData saveData = new SaveData
        {
            level = 3,
            position = player.transform.position,
            rotation = player.transform.rotation,
            //inventory = InventoryManager.Instance.Items //To Implement
            inventory = new InventoryItem[] { new InventoryItem {name="Crow Key",count=1,slot=0}, new InventoryItem { name = "Prism", count = 2, slot = 1 } }
        };
        string toJSON = JsonUtility.ToJson(saveData);
        File.WriteAllText("Assets/Resources/Saves/save_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".json", toJSON);
    }

    public void Load(string save)
    {
        string fromJSON = Resources.Load<TextAsset>("Saves/" + save).text;
        SaveData saveData = JsonUtility.FromJson<SaveData>(fromJSON);
        player.transform.position = saveData.position;
        player.transform.rotation = saveData.rotation;
    }
}
