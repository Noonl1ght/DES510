using UnityEngine;
using FMODUnity;

public class HighlightButton : MonoBehaviour
{
    [SerializeField] GameObject highlight;
    [SerializeField] GameObject pointer;

    private void OnEnable()
    {
        DisableHighlight();
    }
    public void ShowHighlight()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/MenuSelect");
        if(highlight != null)
        {
            highlight.SetActive(true);
        }
        if(pointer != null)
        {
            pointer.SetActive(true);
        }
    }

    public void DisableHighlight()
    {
        if (highlight != null)
        {
            highlight.SetActive(false);
        }
        if (pointer != null)
        {
            pointer.SetActive(false);
        }
    }
}
