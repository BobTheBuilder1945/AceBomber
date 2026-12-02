using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ShiftSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Volume mainCamVolume;
    [SerializeField] private GameObject radar;
    [SerializeField] private PauseMenuHandler pauseMenuHandler;
    [SerializeField] private RenderObjects thermalRenderObj;
    [SerializeField] private GameObject targetThermalGlow;
    [SerializeField] private GameObject[] enemyRockets;

    private PlayerInputActions inputActions;
    private bool isRadarActive = true;
    private bool isThermalActive = false;

    void Awake()
    {
        thermalRenderObj.SetActive(false);
        
        inputActions = new PlayerInputActions();

        inputActions.Player.ShiftSystem.performed += ctx => HandleShift();
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        CheckGlow();
    }

    private void HandleShift()
    {
        if(EndGameScreenHandler.isGameOver || RocketSwitcher.isSwitching || pauseMenuHandler.isPaused) return;
        
        if(isRadarActive) ShiftToThermal();

        else if(isThermalActive) ShiftToRadar();
    }

    private void ShiftToThermal()
    {
        if(isThermalActive) return;

        isRadarActive = false;
        isThermalActive = true;

        thermalRenderObj.SetActive(true);

        targetThermalGlow.SetActive(true);

        // CheckGlow();

        mainCamVolume.weight = 1f;

        radar.SetActive(false);
    }

    private void ShiftToRadar()
    {
        if(isRadarActive) return;

        isRadarActive = true;
        isThermalActive = false;

        thermalRenderObj.SetActive(false);

        targetThermalGlow.SetActive(false);

        // CheckGlow();

        mainCamVolume.weight = 0f;

        radar.SetActive(true);
    }

    private void CheckGlow()
    {
        foreach(var rocket in enemyRockets)
        {
            if (rocket.GetComponent<EnemyRocketNavigation>().isLaunched)
            {
                GameObject glow = rocket.transform.Find("ThermalGlow").gameObject;

                if(isThermalActive) glow.SetActive(true);

                if(isRadarActive) glow.SetActive(false);
            }
        }

        if(RocketSwitcher.activeRockets.Count < 2) return;

        foreach(var rocket in RocketSwitcher.activeRockets)
        {
            GameObject glow = rocket.transform.Find("ThermalGlow").gameObject;

            if(isThermalActive) glow.SetActive(true);

            if(isRadarActive || rocket == RocketSwitcher.activeRocket) glow.SetActive(false);
        }
    }
}
