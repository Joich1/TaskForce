using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class InventoryItem
{
    public string itemName;     // Name of the item
    public int quantity;        // Quantity of the item
    public bool isConsumable;   // Se gasta 1 quando usado
}
public class InventorySystem : MonoBehaviour
{

}
