using UnityEngine;

public class AddRocket : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DroneController controller;

    private PlayerInputActions inputActions;

    void Awake()
    {
        inputActions = new PlayerInputActions();

        inputActions.Player.AddRocket.performed += ctx => InitRocket();
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    private void InitRocket()
    {
        if(RocketManager.rocketCount == 2 || !controller.isLaunched) return;

        RocketManager.rocketCount++;
    }
}
