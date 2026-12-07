using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject m_slotPrefab;
    public List<ItemSlot> ItemSlot = new List<ItemSlot>();
    public List<ItemSlot> NarrativeItemSlot = new List<ItemSlot>();

    public void Start()
    {
        Inventory.current.OnInventoryChangedEvent += UpdateInventory;
    }

    private void UpdateInventory()
    {
        DrawKeyItemInventory();
        foreach (ItemSlot t in ItemSlot)
        {
            //do something with questionmark sprite
        }
        
    }

    public void DrawKeyItemInventory()
    {
        int slotCount = 0;
        int narrativeSlotCount = 0;

        foreach (InventoryItem item in Inventory.current.keyInventory)
        {
            ItemSlot[slotCount].Set(item);
            slotCount++;
        }

        foreach (InventoryItem item in Inventory.current.narrativeInventory)
        {
            NarrativeItemSlot[narrativeSlotCount].Set(item);
            narrativeSlotCount++;
        }
    }

    /*public void AddInventorySlot(InventoryItem item)
    {
        GameObject obj = Instantiate(m_slotPrefab);
        obj.transform.SetParent(transform, false);

        ItemSlot slot = obj.GetComponent<ItemSlot>();
        slot.Set(item);
    }*/
}
