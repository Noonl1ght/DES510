
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GameObject currentSpritePrefab;

    public void OnItemPress()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/ItemSelect");
    }

    private void HandleSprite(DialogueData dialogueData)
    {
        if (dialogueData.spritePrefab == null)
        {
            return;
        }

        if (currentSpritePrefab != null)
        {
            Destroy(currentSpritePrefab);
            currentSpritePrefab = null;
        }
    }
}
