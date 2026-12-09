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

    [SerializeField] private GameObject ItemNameObject;

    public void Set(InventoryItem item)
    {
        itemObject = item.data;
        m_icon.sprite = itemObject.icon;
        m_icon.SetNativeSize();
    }

    public void OnItemPress()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/MenuSelect");
        InventoryDescription.SetActive(true);
        ItemDescription.GetComponent < TMP_Text >().text = itemObject.Description;
        ItemImage.GetComponent<Image>().sprite = itemObject.fullImage;
        ItemImage.GetComponent<Image>().SetNativeSize();
    }

    public void OnPointerEnter()
    {
        ItemNameObject.SetActive(true);
        ItemNameObject.GetComponent<TMP_Text>().text = itemObject.itemName;
    }

    public void OnPointerExit()
    {
        ItemNameObject.SetActive(false);
        ItemNameObject.GetComponent<TMP_Text>().text = "";

    }

}
