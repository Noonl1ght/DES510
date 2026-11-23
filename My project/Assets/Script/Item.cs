using UnityEngine;

public class Item
{
    [SerializeField] private ScriptableObject NarrativeItem1;
    
    public enum ItemType
    {
        NarrativeItem1,
        NarrativeItem2,
        NarrativeItem3,
        NarrativeItem4,
        NarrativeItem5,
    }

    public ItemType itemType;
    public int amount;
}
