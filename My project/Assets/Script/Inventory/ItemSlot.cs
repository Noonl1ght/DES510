using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private Image m_icon;
    [SerializeField] private TextMeshProUGUI m_Description;

    public void Set(InventoryItem item)
    {
        m_icon.sprite = item.data.icon;
        m_icon.SetNativeSize();
        m_Description.text = item.data.Description;
    }
}
