using UnityEngine;

public class InventorySwitch : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] bool switchToNarrative;

    public void SwitchPanel()
    {
        if (switchToNarrative)
        {
            animator.SetTrigger("SwitchToNarrative");
        }
        else
        {
            animator.SetTrigger("SwitchToKey");
        }
    }
}
