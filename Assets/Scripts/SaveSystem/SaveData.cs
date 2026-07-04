using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class SaveData
{
    public int health;
    public int ammo;

    public float playerPosX;
    public float playerPosY;
    public float playerPosZ;

    public List<string> inventoryItems = new List<string> ();
    
}

