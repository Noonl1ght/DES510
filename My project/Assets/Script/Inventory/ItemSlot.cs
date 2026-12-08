using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using FMODUnity;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private Image m_icon;
    public ItemObject itemObject;
    [SerializeField] private GameObject InventoryDescription;
    [SerializeField] private GameObject ItemDescription;
    [SerializeField] private GameObject ItemImage;

    public void Set(InventoryItem item)
    {
        itemObject = item.data;
        Debug.Log(itemObject.name);
        m_icon.sprite = itemObject.icon;
        m_icon.SetNativeSize();
    }

    public void OnItemPress()
    {
        Debug.Log(itemObject.name);
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/MenuSelect");
        InventoryDescription.SetActive(true);
        ItemDescription.GetComponent < TMP_Text >().text = itemObject.Description;
        ItemImage.GetComponent<Image>().sprite = itemObject.fullImage;
        ItemImage.GetComponent<Image>().SetNativeSize();
    }


}
