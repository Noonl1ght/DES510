using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ItemObject", menuName = "Scriptable Objects/ItemObject")]
public class ItemObject : ScriptableObject
{
    public string id;
    public string itemName;
    public Sprite icon;
    public ItemType itemType;
    public string Description;

}

public enum ItemType
{
    NarrativeItem,
    KeyItem
}