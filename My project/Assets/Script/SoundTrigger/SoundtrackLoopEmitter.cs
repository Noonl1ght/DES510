using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class SoundtrackLoopEmitter : MonoBehaviour
{
    public FMODUnity.StudioEventEmitter LoopEmitter;
    public GameObject Player;
    public Collider2D collider;

    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }
    private void Update()
    {
        if (Player != null)
        {
            
            if (collider.OverlapPoint(Player.transform.position))
            {
                if (!LoopEmitter.IsPlaying())
                {
                    LoopEmitter.Play();
                }
            }
            else
            {
                if (LoopEmitter.IsPlaying())
                {
                    LoopEmitter.Stop();
                }
            }
        }
        
    }
}
