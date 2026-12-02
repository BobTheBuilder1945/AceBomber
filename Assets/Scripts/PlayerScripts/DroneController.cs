using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private ContactHandler contactHandler;
    [SerializeField] private PlayerAudio playerAudio;

    [Header("Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float yawSpeed = 30f;
    [SerializeField] private float pitchSpeed = 30f;
    [SerializeField] private float rollStrength = 60f;
    [SerializeField] private float rollSpeed = 6f;

    public bool isActive;

    private PlayerInputActions inputActions;
    private Vector2 moveInput;
    public bool isLaunched = false;
    private float currentRoll;

    private GameObject crosshair;
    private PauseMenuHandler pauseMenu;

    void Awake()
    {
        isLaunched = false;
        
        inputActions = new PlayerInputActions();

        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        inputActions.Player.Launch.performed += ctx => isLaunched = true;
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Start()
    {
        if(!TutorialHandler.isTutorialActive)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        crosshair = GameObject.FindGameObjectWithTag("Crosshair");
        pauseMenu = GameObject.FindGameObjectWithTag("PauseMenu").GetComponent<PauseMenuHandler>();
        
        crosshair.SetActive(true);
    }

    void FixedUpdate()
    {
        if(!isLaunched) return;

        if(isLaunched && !isActive)
        {
            inputActions.Disable();
        }
        else
        {
            inputActions.Enable();
        }

        if (contactHandler.isExploded)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            return;
        }

        playerAudio.PlayRocketAudio();

        float yaw = moveInput.x;
        float pitch = moveInput.y;

        //Roll
        float targetRoll = -yaw * rollStrength;

        currentRoll = Mathf.Lerp(currentRoll, targetRoll, rollSpeed * Time.fixedDeltaTime);

        Quaternion roll = Quaternion.Euler(0f, 0f, currentRoll);

        //Applying rotation
        Quaternion baseRotation = rb.rotation;

        Quaternion pitchYaw = Quaternion.Euler(pitch * pitchSpeed * Time.fixedDeltaTime, yaw * yawSpeed * Time.fixedDeltaTime, 0f);

        baseRotation *= pitchYaw;

        rb.MoveRotation(baseRotation * roll);

        rb.linearVelocity = rb.rotation * Vector3.forward * speed;
    }
}
