using System;
using UnityEngine;

[Serializable]
public struct ItemRequirement
{
    public ItemObject itemData;
    public int amount;

    public bool HasRequirement()
    {
        InventoryItem item = Inventory.current.Get(itemData);

        if(item == null || item.stackSize < amount) { return false; }

        return true;
    }
}
