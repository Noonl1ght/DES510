using NUnit.Framework;
using System.Collections.Generic;
using System;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.VisualScripting;

[RequireComponent(typeof(Collider))]
public class Inventory : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] GameObject uiItemPrefab;

    [Header("References")]
    [SerializeField] Inventory inventory;
    [SerializeField] Transform uiInvenotryParent;

    [Header("State")]
    [Header("SerializeField")]
    SerializedDictionary<string, GameObject> invenotoryUI = new();

    /*public void AddUIItem(string inventoryId, Item item)
    {
        var itemUI = Instantiate(uiItemPrefab).GetComponent<ItemUI>();
        itemUI.transform.SetParent(uiInvenotryParent);
        inventory.Add(inventoryId, item.gameObject);
        itemUI.Initialize(inventoryId, item, inventory.DropItem);
        itemUI.Initialize(inventoryId, item, inventory.DropItem);
    }

    public void RemoveUIItem(string inventoryId)
    {
        var itemUI = inventory.GetValueOrDefault(inventoryId);
        inventory.remove(inventoryId);
    }*/
}
