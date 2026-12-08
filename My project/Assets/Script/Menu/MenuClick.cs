using UnityEngine;
using FMODUnity;

public class MenuClick : MonoBehaviour
{
    public void PlayClickSFX()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/menuClick");
    }
}
