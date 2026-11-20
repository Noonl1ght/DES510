using UnityEngine;

[System.Serializable]
public class DialogueData 
{
    public string dialogue;
    public GameObject spritePrefab;

    public SpriteAction spriteAction;
}

public enum SpriteAction
{
    Default,
    DeleteSprite,
}
