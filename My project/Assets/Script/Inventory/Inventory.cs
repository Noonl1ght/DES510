using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private Dictionary<ItemObject, InventoryItem> m_itemDictionary = new Dictionary<ItemObject, InventoryItem>();
    public List<InventoryItem> keyInventory = new List<InventoryItem>();
    public List<InventoryItem> narrativeInventory = new List<InventoryItem>();

    public static Inventory current;
    public event Action OnInventoryChangedEvent;

    private void Awake()
    {
        current = this;

        keyInventory = new List<InventoryItem>();
        narrativeInventory = new List<InventoryItem> ();
        m_itemDictionary = new Dictionary<ItemObject, InventoryItem>();
    }


    public void AddItem(ItemObject referenceData)
    {
        if (m_itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            Debug.Log("Item already exist, add to stack");
            value.AddtoStack();
        }
        else
        {
            Debug.Log("Added Item: " +  referenceData.name);
            InventoryItem newItem = new InventoryItem(referenceData);
            
            if(referenceData.itemType == ItemType.KeyItem)
            {
                keyInventory.Add(newItem);
            }
            if(referenceData.itemType == ItemType.NarrativeItem)
            {
                narrativeInventory.Add(newItem);
            }
            m_itemDictionary.Add(referenceData, newItem);
        }
        OnInventoryChangedEvent?.Invoke();
    }

    public void Remove(ItemObject referenceData)
    {
        if (m_itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            value.RemoveFromStack();

            if (value.stackSize == 0)
            {
                if (referenceData.itemType == ItemType.KeyItem)
                {
                    keyInventory.Remove(value);
                }
                if (referenceData.itemType == ItemType.NarrativeItem)
                {
                    narrativeInventory.Remove(value);
                }
                m_itemDictionary.Remove(referenceData);
            }
            OnInventoryChangedEvent?.Invoke();
        }
    }

    public InventoryItem Get(ItemObject referenceData)
    {
        if (m_itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            return value;
        }
        return null;
    }
}