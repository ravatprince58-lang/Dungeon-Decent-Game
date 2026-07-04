using UnityEngine;
using System.IO;
using System;
public class SaveManager : MonoBehaviour
{
   
    public static SaveManager instance;

    private string savePath;

    private void Awake()
    {
        instance = this;

        savePath = Application.persistentDataPath + "/save.json";
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();

        PlayerHealth health = FindObjectOfType<PlayerHealth>();
        InventorySystem inventory = FindObjectOfType<InventorySystem>();
        Transform player = GameObject.FindGameObjectWithTag("player").transform;

        data.playerPosX = player.position.x;
        data.playerPosY = player.position.y;

        foreach(ItemData item in inventory.items)
        {
            data.inventoryItems.Add(item.itemName);
        }

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Game Save");
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            return;
        }

        string json = File.ReadAllText(savePath);

        SaveData data = JsonUtility.FromJson<SaveData>(json);

        PlayerHealth health = FindObjectOfType<PlayerHealth>();

        InventorySystem inventory = FindObjectOfType<InventorySystem>();

        Transform player = GameObject.FindGameObjectWithTag("player").transform;

        health.currenHealth = data.health;

        player.position = new Vector3(data.playerPosX, data.playerPosY, 0);

        inventory.onInventoryChanged?.Invoke();

        Debug.Log("Game Load");
    }
}
