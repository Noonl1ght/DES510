using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ItemWorld : MonoBehaviour
{
    public ItemObject referenceItem;
    [SerializeField] bool overrideWaitForDialogue = false;
    ItemNotification notification;
    private void Start()
    {
        notification = FindAnyObjectByType<ItemNotification>();
    }
    public void OnHandlePickupItem()
    {
        Inventory.current.AddItem(referenceItem);
        notification.CallNotification(referenceItem.itemName, overrideWaitForDialogue);
        Destroy(gameObject);
    }
}
