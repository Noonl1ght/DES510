using UnityEngine;


public class GameEventsManager : MonoBehaviour
{
    public DialogueEvents dialogueEvents;

    private static GameEventsManager _instance;
    public static GameEventsManager instance
    {
        get
        {
            if (!_instance)
            {
                _instance = new GameObject().AddComponent<GameEventsManager>();
                _instance.name = _instance.GetType().ToString();
                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }
    }



    private void Awake()
    {
        dialogueEvents = new DialogueEvents();
    }
}
