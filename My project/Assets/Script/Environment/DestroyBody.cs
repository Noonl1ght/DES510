using UnityEngine;
using FMODUnity; 

public class DestroyBody : MonoBehaviour
{
    [SerializeField]GameObject key;
    [SerializeField]GameObject blood;
    [SerializeField]GameObject body;

    private void Awake()
    {
        blood.SetActive(false);
        body.SetActive(false);
    }
    private void Update()
    {
        if(key == null)
        {
            blood.gameObject.SetActive(true);
            body.gameObject.SetActive(true);
            FMODUnity.RuntimeManager.PlayOneShot("event:/BodyDrag");

            this.gameObject.SetActive(false);
        }
    }

}
