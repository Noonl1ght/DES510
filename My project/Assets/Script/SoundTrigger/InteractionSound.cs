using FMODUnity;
using UnityEngine;

public class InteractionSound : MonoBehaviour
{
    [Header("Sounds")]

    public StudioEventEmitter InteractSound;
    public StudioEventEmitter Soundtrack;

    //[Header("Items")]
    //private GameObject this;

    [Header("Player")]
    public GameObject Player;

    public GameObject DB;
    private bool HasPlayed = false;

    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (!HasPlayed) 
        {

            if (DB.activeSelf && IsPlayerTouchingItem())///replace with interacting sign
            {
                Debug.Log("Now playing interaction sound");
                InteractSound.Play();
                Soundtrack.Play();
                HasPlayed = true;
            }
        }
    }

    private bool IsPlayerTouchingItem()
    {
        if (Player == null)
        {
            Debug.Log("player or item not exist.");
            return false;
        }
        Collider2D playerCol = Player.GetComponent<Collider2D>();
        Collider2D itemCol = GetComponent<Collider2D>();
        if (playerCol == null || itemCol == null)
        {
            Debug.Log("player or item has no collider");
            return false;
        }

        return playerCol.IsTouching(itemCol);
    }
}
