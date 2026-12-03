using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
public class EnemyResetPlayer : MonoBehaviour
{
    public FOV_2 FOV;
    public GameObject Player;
    public GameObject RespawnPoint;
    public float RespawnTime = 2f;
    public Collider2D enemyCollider;
    private Collider2D playerCollider;
    public FMODUnity.StudioEventEmitter EnemyResetSound;
    public FMODUnity.StudioEventEmitter EnemySeenSound;
    public event System.Action<EnemyResetPlayer> OnPlayerRespawned;
    [Header("Line Settings")]
    public LineRenderer linePrefab;
    public float lineDuration = 0.6f; // Duration for which the line will be visible
    private LineRenderer currentLine;
    private float ResetTimer = 0f; // Timer to prevent immediate re-reset
    private float RespawnTimer = 0f; //Timer to count down to respawn
    private ScreenTransition transition;

    [SerializeField]private CamerasManager camerasManager;
    [SerializeField]private CinemachineCamera killCam;
    [SerializeField]private CinemachineCamera previousCamera;
    void Start()
    {
        transition = Object.FindAnyObjectByType<ScreenTransition>();
        Player = GameObject.FindGameObjectWithTag("Player");
        playerCollider = Player.GetComponent<Collider2D>();
        camerasManager = FindAnyObjectByType<CamerasManager>();
        killCam = GetComponentInChildren<CinemachineCamera>();
    }


    void Update()
    {
        if (ResetTimer > 0) ResetTimer -= Time.deltaTime;
        if (RespawnTimer <= 0 && ResetTimer <= 0 && (FOV.CanSeePlayer || Physics2D.IsTouching(enemyCollider, playerCollider))) // if spotted or touching player, player is dead
        {
            ShowLineAndFade();//for design purpose, show line from enemy to player and fade it out
            ResetPlayer();
        }
        if (RespawnTimer > 0)
        {
            var PlayerMovement = Player.GetComponent<Movement>();
            var PlayerRB = Player.GetComponent<Rigidbody2D>();
            var PlayerAnimator = Player.GetComponentInChildren<Animator>();
            PlayerMovement.enabled = false; // Disable player movement while respawning
            PlayerRB.linearVelocity = Vector2.zero; // Stop player movement immediately
            PlayerAnimator.SetFloat("speed", 0f); // Reset animator velocity
            RespawnTimer -= Time.deltaTime;
            if (RespawnTimer <= 0)
            {
                Player.transform.position = RespawnPoint.transform.position;
                EnemyResetSound.Play();
                //Camera.target = Player.transform;//////////////////////////////////

                camerasManager.SwitchCamera(previousCamera);//switch to using cinemachine
                previousCamera = null;

                RespawnTimer = 0;
                PlayerMovement.enabled = true;
                transition.TransitionIn();
                OnPlayerRespawned?.Invoke(this);
                Debug.Log("OnPlayerRespawned sent. the enemy is" + (this));
            }
        }

    }
    void ResetPlayer()
    {
        transition.TransitionOut();
        ResetTimer = (float)(RespawnTime + 0.5);
        RespawnTimer = RespawnTime;
        //Camera.target = enemyCollider.transform;//////////////////

        previousCamera = camerasManager.activeCamera;
        camerasManager.SwitchCamera(killCam);//switch to using cinemachine

        EnemySeenSound.Play();

    }

    void ShowLineAndFade()
    {
        if (currentLine != null) return;

        LineRenderer line = Instantiate(linePrefab);
        line.positionCount = 2;
        line.SetPosition(0, transform.position);
        line.SetPosition(1, Player.transform.position);
        currentLine = line; // store reference to the current line
        StartCoroutine(FadeLine(line));
    }

    IEnumerator FadeLine(LineRenderer line)
    {
        line.startColor = Color.white;
        line.endColor = Color.red;

        float elapsedTime = 0f;
        Color startColor = line.startColor;
        Color endColor = line.endColor;
        line.startWidth = 0.05f;
        line.endWidth = 0.01f;
        while (elapsedTime < lineDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / lineDuration);
            line.startColor = new Color(startColor.r, startColor.g, startColor.b, alpha);
            line.endColor = new Color(endColor.r, endColor.g, endColor.b, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        Destroy(line.gameObject);
        currentLine = null;
    }
}