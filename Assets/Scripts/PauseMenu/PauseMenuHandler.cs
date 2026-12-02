using UnityEngine;

public class PauseMenuHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject radar;
    [SerializeField] private GameObject pipCam;
    [SerializeField] private GameObject altitudeGauge;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private ShiftSystem shiftSystem;

    private PlayerInputActions inputActions;
    public bool isPaused = false;
    private PlayerAudio playerAudio;

    void Awake()
    {
        Time.timeScale = 1;

        inputActions = new PlayerInputActions();

        inputActions.Player.PauseMenu.performed += ctx => PauseState();
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    private void PauseState()
    {
        if(EndGameScreenHandler.isGameOver || RocketSwitcher.isSwitching) return;

        playerAudio = RocketSwitcher.activeRocket.GetComponent<PlayerAudio>();

        if (!isPaused)
        {
            Pause();
        }
        else
        {
            Resume();
        }
    }

    private void Pause()
    {
        if(TutorialHandler.isTutorialActive) return;
        
        isPaused = true;

        Time.timeScale = 0;

        playerAudio.PlayPauseOpenAudio();

        pauseMenuPanel.SetActive(true);

        settingsPanel.SetActive(false);
        
        radar.SetActive(false);
        pipCam.SetActive(false);
        altitudeGauge.SetActive(false);
        crosshair.SetActive(false);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Resume()
    {
        isPaused = false;

        Time.timeScale = 1;

        playerAudio.PlayPauseCloseAudio();

        pauseMenuPanel.SetActive(false);

        if(shiftSystem.isRadarActive) radar.SetActive(true);
        
        pipCam.SetActive(true);
        altitudeGauge.SetActive(true);
        crosshair.SetActive(true);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
