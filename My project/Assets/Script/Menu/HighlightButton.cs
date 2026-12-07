using UnityEngine;

public class HighlightButton : MonoBehaviour
{
    [SerializeField] GameObject highlight;
    [SerializeField] GameObject pointer;

    public void ShowHighlight()
    {
        highlight.SetActive(true);
        pointer.SetActive(true);
    }

    public void DisableHighlight()
    {
        highlight.SetActive(false);
        pointer.SetActive(false);
    }
}
