using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public class TestInventoryFiller : MonoBehaviour
{
    [SerializeField] List<ItemObject> allItems;

    private void Start()
    {
        foreach (var item in allItems)
        {
            Inventory.current.AddItem(item);
        }
    }
}
