using UnityEngine;
using System.Collections;
using FMODUnity;

public class ChaseSceneDirector : MonoBehaviour
{
    private EnemyPathFindingRoute PathFinding;
    private GameObject PatrolRoute;
    private GameObject Player;
    private bool HasReset;
    [SerializeField] private EnemyResetPlayer Reset;
    [SerializeField] private GameObject TargetEnemy;// Reference to the specific enemy that should reset when the player respawns
    [SerializeField] private GameObject TargetDoor;// Reference to the specific door that should close when the player exits the chasing area
    [SerializeField] private GameObject GetOut;

    private Vector2 EnterPosition;
    private Vector2 ExitPosition;
    private bool IsPlayerInChasingArea;
    [SerializeField] private Vector2 InitialPosition;// Store the initial position of the enemy

    [SerializeField] private DialogueObject EscapedDialogue;
    [SerializeField] private DialogueScript dialogueScript;

    [Header("Sounds")]
    public StudioEventEmitter ChaseAreaMusic;// Reference to the FMOD Studio Event Emitter for the chase music, exposed for chase trigger
    public StudioEventEmitter ChaseAreaRunMusic;// Reference to the FMOD Studio Event Emitter for the chase Run music, exposed for chase trigger

    [Range((float)0.01, (float)0.5)] public float SpaceSwitchDamper = 0.8f;
    [Range(0, 1)] private float RightSpaceValue = 0f;
    [Range(0, 1)] public float LeftSpaceValue = 0f;
    private float TargetSpaceValue = 0f;
    private float CurrentSpaceValue = 0f;
    private bool PreviousChasing = false;
    void Start()
    {
        FMODUnity.RuntimeManager.StudioSystem.getParameterByName("SpaceOpen_Closed", out float v);
        RightSpaceValue = v;
        PathFinding = FindAnyObjectByType<EnemyPathFindingRoute>();
        PatrolRoute = FindAnyObjectByType<EnemyRoute>()?.gameObject;
        Player = GameObject.FindWithTag("Player");
        InitialPosition = TargetEnemy.transform.position; // Store the initial position of the enemy
    }

    private void OnEnable()
    {
        Reset.OnPlayerRespawned += HandleRespawned;
    }
    void HandleRespawned(EnemyResetPlayer source)
    {
        Debug.Log("Player has respawned. Resetting enemy behavior.");
        if (source.gameObject != TargetEnemy) return;
        Debug.Log("The enemy is the target enemy. Reset enemy!");
        ResetEnemy();
    }
    void ResetEnemy()
    {
        //PathFinding.enabled = false;
        //PatrolRoute.SetActive(true) ;
        TargetEnemy.transform.position = InitialPosition;//continue chasing from the initial position of the enemy
    }
    void OnTriggerEnter2D(Collider2D Other)
    {
        if (Other == Player.GetComponent<Collider2D>())
        {

            EnterPosition = Other.transform.position;

        }
    }

    void OnTriggerExit2D(Collider2D Other)
    {
        if (Other == Player.GetComponent<Collider2D>())
        {
            ExitPosition = Other.transform.position;
            //player go from right to left, enter chasing area
            if (EnterPosition.x - ExitPosition.x > 0 && PathFinding.enabled == false)
            {
                IsPlayerInChasingArea = true;
                TargetSpaceValue = LeftSpaceValue;
                ChaseAreaMusic.Play();
                //ChaseAreaMusic.SetParameter("TenseFlag", 0);
            }
            //player get out of the chasing area when enemy is chasing, finish chasing and lock door
            else if (EnterPosition.x - ExitPosition.x < 0 && PathFinding.enabled == true)
            {
                IsPlayerInChasingArea = false;
                PathFinding.enabled = false;
                TargetSpaceValue = RightSpaceValue;
                ChaseAreaRunMusic.Stop();
                StartCoroutine(RunDoorCloseRoutine(FindAnyObjectByType<ScreenTransition>(), TargetDoor));
                //ChaseAreaMusic.SetParameter("TenseFlag", 3);
            }
            //player get out of the chasing area when enemy is not chasing
            else if (EnterPosition.x - ExitPosition.x < 0 && PathFinding.enabled == false)
            {
                IsPlayerInChasingArea = false;
                TargetSpaceValue = RightSpaceValue;
            }
        }
    }

    void Update()
    {
        if (!PreviousChasing && PathFinding.enabled)
        { 
            ChaseAreaMusic.SetParameter("TenseFlag", 1);
        }
        
        if (CurrentSpaceValue == TargetSpaceValue) return;
        else
        {
            if (Mathf.Abs(CurrentSpaceValue - TargetSpaceValue) > 0.001f)
            {
                CurrentSpaceValue = CurrentSpaceValue + SpaceSwitchDamper * (TargetSpaceValue - CurrentSpaceValue);
            }
            else CurrentSpaceValue = TargetSpaceValue;
        }
        PreviousChasing = PathFinding.enabled;
    }

    private IEnumerator RunDoorCloseRoutine(ScreenTransition transition, GameObject Door)
    {
        transition.TransitionOut();
        yield return new WaitForSeconds(1f);
        //yield return new WaitForSeconds(transition.FadeOutDuration); 
        transition.TransitionIn();
        Player.transform.position = GetOut.transform.position;
        if (Door != null) Door.SetActive(true);
        PatrolRoute.SetActive(true);
        dialogueScript.ShowDialogue(EscapedDialogue);
        gameObject.SetActive(false);
    }
    void OnDrawGizmosSelected() //visual debug
    {
        Gizmos.color = Color.cyan;
        {
            Gizmos.DrawSphere(InitialPosition, 0.12f);
        }

    }
}
