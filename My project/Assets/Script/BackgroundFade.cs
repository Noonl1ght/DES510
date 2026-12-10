using FMOD.Studio;
using UnityEngine;

public class BackgroundFade : MonoBehaviour
{
    [SerializeField] SpriteRenderer fadeSprite;
    Transform playerTransform;
    [SerializeField] bool isFading;
    bool triggered;
    [SerializeField] float maxDist = 10;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered)
            return;

        isFading = true;
        triggered = true;
    }

    private void Update()
    {
        if (isFading)
        {
            float dif = playerTransform.position.x - transform.position.x;
            if (dif <= 0)
            {
                dif = 0; 
                return;
            }
            float scaledValue = dif / maxDist;
            if(scaledValue >= 1)
            {
                scaledValue = 1;
                isFading = false;
            }
            Color temp = new Color (1, 1, 1, scaledValue);
            fadeSprite.color = temp;
        }
    }
}
