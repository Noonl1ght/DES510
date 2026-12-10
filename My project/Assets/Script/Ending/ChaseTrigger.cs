using UnityEditor.Analytics;
using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class ChaseTrigger : MonoBehaviour
{
    public EnemyPathFindingRoute EnemyPathFindingRoute;
    [SerializeField] private GameObject Collectable;
    [SerializeField] private DialogueObject TargetDialogue;
    [SerializeField] private float pauseBeforeChase = 1.5f;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject enemy;
    [SerializeField] private ChaseSceneDirector ChaseSceneDirector;

    public bool HasTriggered = false;
    private GameObject Camera;
    private CamerasManager camerasManager;
    [SerializeField]private CinemachineCamera killCam;
    [SerializeField]private CinemachineCamera previousCamera;
    private void OnEnable()
    {
        Camera = GameObject.FindWithTag("MainCamera");
        TargetDialogue = Collectable.GetComponent<ItemDestruction>().dialogueObject;
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += TriggerChase;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue -= TriggerChase;
    }

    private void Start()
    {
        camerasManager = FindAnyObjectByType<CamerasManager>();
    }

    void TriggerChase(DialogueObject dialogueObject)
    {
        Debug.Log("recieved dialogue end");
        if (dialogueObject == TargetDialogue && !HasTriggered)
        {
            StartCoroutine(ChaseRoutine());
            //EnemyPathFindingRoute.enabled = true;
            Debug.Log("Player collected keyitem. Enemy chase routine activated.");

        }
    }

    private IEnumerator ChaseRoutine()
    {
        ChaseSceneDirector.ChaseAreaMusic.Stop();
        EnemyPathFindingRoute.enabled = true;
        var minimumScale = 0f;
        var cameraMovement = Camera.GetComponent<CameraMovement>();

        //cameraMovement.target = enemy.transform;/////////////////////////////
        previousCamera = camerasManager.activeCamera;
        camerasManager.SwitchCamera(killCam);//switch to using cinemachine
        enemy.GetComponent<EnemyResetPlayer>().enabled = false;

        yield return new WaitForSecondsRealtime(0.5f);

        // ---- slow down ----
        float originalTimeScale = Time.timeScale;
        const float slowDownDuration = 0.5f;
        float t = 0f;
        while (t < slowDownDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / slowDownDuration);
            Time.timeScale = Mathf.SmoothStep(originalTimeScale, minimumScale, p);
            yield return null;
        }
        Time.timeScale = minimumScale;// freeze game

        Debug.Log("⚠Enemy will start chase!");
        FMODUnity.RuntimeManager.PlayOneShot("event:/Seen");
        yield return new WaitForSecondsRealtime(pauseBeforeChase);

        // ---- speed up ----
        ChaseSceneDirector.ChaseAreaRunMusic.Play();
        const float speedUpDuration = 0.8f;
        t = 0f;
        while (t < speedUpDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / speedUpDuration);
            Time.timeScale = Mathf.SmoothStep(minimumScale, originalTimeScale, p);
            yield return null;
        }

        //cameraMovement.target = player.transform;////////////////////////////
        camerasManager.SwitchCamera(previousCamera);//switch to using cinemachine
        previousCamera = null;
        enemy.GetComponent<EnemyResetPlayer>().enabled = true;

        Time.timeScale = originalTimeScale;// recover
        HasTriggered = true;
    }
}
