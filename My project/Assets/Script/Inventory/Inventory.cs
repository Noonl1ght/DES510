using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory: MonoBehaviour
{
    public Dictionary<ItemObject, InventoryItem> m_itemDictionary = new Dictionary<ItemObject, InventoryItem>();
    public List<InventoryItem> keyInventory = new List<InventoryItem>();
    public List<InventoryItem> narrativeInventory = new List<InventoryItem>();

    public static Inventory current;
    public event Action OnInventoryChangedEvent;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);

        if (!current)
        {
            Debug.Log("We HAVE NO CURRENT PANIC!");
            current = this;
            return;
        }

        keyInventory = current.keyInventory;
        narrativeInventory = current.narrativeInventory;
        m_itemDictionary = current.m_itemDictionary;

        Destroy(current.gameObject);
        current = this;

        /*keyInventory = new List<InventoryItem>();
        narrativeInventory = new List<InventoryItem> ();
        m_itemDictionary = new Dictionary<ItemObject, InventoryItem>();*/
    }


    public void AddItem(ItemObject referenceData)
    {
        if (m_itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            value.AddtoStack();
        }
        else
        {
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
            Debug.Log("Added " + referenceData.name + " to the dictionary");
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
        else
        {
            Debug.Log(referenceData.name + " not found in dictionary");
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