using System;
using UnityEditor.Rendering;
using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    public ItemObject data;
    public int stackSize;

    public InventoryItem(ItemObject source)
    {
        data = source;
        AddtoStack();
    }

    public void AddtoStack()
    {
        stackSize++;
    }

    public void RemoveFromStack()
    {
        stackSize--;
    }
}