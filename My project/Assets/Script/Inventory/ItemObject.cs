using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ItemObject", menuName = "Scriptable Objects/ItemObject")]
public class ItemObject : ScriptableObject
{
    public string id;
    public string itemName;
    public Sprite icon;
    public Sprite fullImage;
    public ItemType itemType;
    public string Description;
    public string flavorText;

}

public enum ItemType
{
    NarrativeItem,
    KeyItem
}