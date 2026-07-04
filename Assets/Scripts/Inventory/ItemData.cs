using UnityEngine;
// this method used to store type of items for fixed list of choise using "enum" and also store data of items using "ScriptableObject"
public enum ItemType
    {
        Medkit,
        Ammo,
        SpeedBoost,
        Shield,
    }

// ScriptableObject is a data container that allows you to store large quantities of shared data independent from script instances.
// It is used to create assets in Unity that can hold data and be reused across multiple game objects or scenes.
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]

// The ItemData class inherits from ScriptableObject, allowing us to create instances of it as assets in the Unity editor.
public class ItemData : ScriptableObject
    {
        public string itemName;
        public ItemType itemType;
        public Sprite icon;
        public int value; // e.g., amount of health restored, ammo count, etc.
    }

