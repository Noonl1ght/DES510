using UnityEngine;

public class ItemWorld : MonoBehaviour
{
    public ItemObject referenceItem;
    //[SerializeField] private GameObject LockedDoor;
    //public ItemObject fullItem;

    public void OnHandlePickupItem()
    {
        Inventory.current.AddItem(referenceItem);
        Destroy(gameObject);
    }

    /*public void OnKeyUsed()
    {
        if(LockedDoor != null)
        {
            Inventory.current.Remove(referenceItem);
            Inventory.current.AddItem(fullItem);
        }
    }*/
}
