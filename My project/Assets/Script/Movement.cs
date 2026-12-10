
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    //referencing UI dialogue box
    [SerializeField] private DialogueScript dialogueScript;
    [SerializeField] private GameObject UI_Inventory;
    [SerializeField] private GameObject DB;
    [SerializeField] private GameObject PauseMenu;
    [SerializeField] private GameObject SettingsMenu;
    [SerializeField] private GameObject DescriptionUI;

    //getter
    public DialogueScript DialogueScript => dialogueScript;

    //using IInteractable to relay interaction data.
    public IInteractable Interactable { get; set; } 

    public static Movement Instance { get; private set; }

    private InputAction _IAPickup;
    private InputAction _IAPMenu;
    private InputAction _IAPPause;


    Rigidbody2D rb;
    Vector2 moveInput;
    private InputAction Interact;
    [SerializeField]Animator animator;
    [SerializeField] float movSpeed;
    [SerializeField] Direction startingDirection = Direction.Down;
    Vector2 velocity = Vector2.zero;
    InventoryPanelController panelController;

    private void Awake()
    {
        SetPlayerStartingDirection();

        /*Instance = this;

        string json = JsonUtility.ToJson(new SaveObject
        {
            position = transform.position,
        });
        File.WriteAllText(Application.dataPath + "/Saves/saveFile.sav", json);

        string json = File.ReadAllText(Application.dataPath + "/Saves/saveFile.sav");
        SaveObject saveObject = JsonUtility.FromJson<SaveObject>(json);
        Debug.Log(saveObject.position);*/
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        dialogueScript = FindAnyObjectByType<DialogueScript>();

        //animator.SetFloat("velocityY", -5);

        //Input system actions.
        _IAPickup = InputSystem.actions.FindAction("Interact");
        _IAPMenu = InputSystem.actions.FindAction("Menu");
        _IAPPause = InputSystem.actions.FindAction("Pause");
    }


    private void Update()
    {
        if (_IAPMenu.WasPressedThisFrame())
        {
            OpenInventory();
        }

        if (_IAPPause.WasPressedThisFrame())
        {
            OpenPauseMenu();
        }
        else if (PauseMenu.activeSelf == false && UI_Inventory.activeSelf == false)
        {
            Time.timeScale = 1;
            return;
        }

    }

    public void OpenInventory()
    {
        if (Time.timeScale == 1 && DB.activeSelf == false && PauseMenu.activeSelf == false)//During normal gameplay doesn not open inventory on top of pause
        {
            Time.timeScale = 0;
            UI_Inventory.SetActive(!UI_Inventory.activeSelf);
            FMODUnity.RuntimeManager.PlayOneShot("event:/UI/UI_Open");
        }
        else if (Time.timeScale == 0 && PauseMenu.activeSelf == false)// Close inventory checks for if pause menu is open on top of inventory
        {
            Time.timeScale = 1;
            UI_Inventory.SetActive(!UI_Inventory.activeSelf);
            DescriptionUI.SetActive(false);
            FMODUnity.RuntimeManager.PlayOneShot("event:/UI/UI_Close");
        }
    }
    private void OpenPauseMenu()
    {
        if (Time.timeScale == 1)// In normal gameplay mode
        {
            Time.timeScale = 0;
            PauseMenu.SetActive(!PauseMenu.activeSelf);
        }
        else if (Time.timeScale == 0 && UI_Inventory.activeSelf == false)// If volume control window is open
        {
            Time.timeScale = 1;
            SettingsMenu.SetActive(false);
            PauseMenu.SetActive(!PauseMenu.activeSelf);
        }
        else if (Time.timeScale == 0 && UI_Inventory.activeSelf == true)// when invenotry is open
        {
            panelController = FindAnyObjectByType<InventoryPanelController>();
            if (panelController.currentState == InventoryState.ItemDescription)
            {
                panelController.BackButton();
                return;
            }

            Time.timeScale = 1;
            UI_Inventory.SetActive(!UI_Inventory.activeSelf);
            DescriptionUI.SetActive(false);
            FMODUnity.RuntimeManager.PlayOneShot("event:/UI/UI_Close");
        }
      
    }

    private void FixedUpdate()
    {
        //character can not move till dialogue is done.
        if (dialogueScript.IsOpen)
        {
            velocity = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("speed", 0);
            return;

        }

        //On interact button pressed start dialogue.
        if (_IAPickup.IsPressed())
        {
            Interactable?.Interact(movement: this);
        }

        velocity = movSpeed * moveInput;
        rb.linearVelocity = velocity;
        UpdateAnimation();
    }

    public void Move(InputAction.CallbackContext inputContext)
    {
        moveInput = inputContext.ReadValue<Vector2>();
    }

    private void UpdateAnimation()
    {
        float speed = Vector3.Magnitude(rb.linearVelocity);

        if (velocity.x != 0 || velocity.y != 0)
        {
            animator.SetFloat("velocityX", velocity.x);
            animator.SetFloat("velocityY", velocity.y);
            animator.SetFloat("speed", speed);
        }
        else
        {
            animator.SetFloat("speed", 0);
        }
    }

    /*public class SaveObject
    {
        public Vector2 position;
    }

   public SaveObject Save()
    {
        return new SaveObject
        {
            position = transform.position,
        };
    }

    public void Load(SaveObject saveObject)
    {
        transform.position = saveObject.position;
    }*/

    //This switches player idle direction at the start of the area to face the direction they should be heading
    void SetPlayerStartingDirection()
    {
        switch (startingDirection)
        {
            case Direction.Up:
                animator.SetFloat("velocityY", 1);
                break;
            case Direction.Down:
                animator.SetFloat("velocityY", -1);
                break;
            case Direction.Left:
                animator.SetFloat("velocityX", -1);
                break;
            case Direction.Right:
                animator.SetFloat("velocityX", 1);
                break;
        }
    }

    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
}
