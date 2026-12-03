using UnityEngine;

public class ItemWorld : MonoBehaviour
{
    public ItemObject referenceItem;

    public void OnHandlePickupItem()
    {
        Inventory.current.AddItem(referenceItem);
        Destroy(gameObject);
    }
}
