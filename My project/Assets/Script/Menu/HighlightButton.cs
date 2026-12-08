using UnityEngine;
using FMODUnity;

public class HighlightButton : MonoBehaviour
{
    [SerializeField] GameObject highlight;
    [SerializeField] GameObject pointer;

    public void ShowHighlight()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/MenuSelect");
        highlight.SetActive(true);
        pointer.SetActive(true);
    }

    public void DisableHighlight()
    {
        highlight.SetActive(false);
        pointer.SetActive(false);
    }
}
