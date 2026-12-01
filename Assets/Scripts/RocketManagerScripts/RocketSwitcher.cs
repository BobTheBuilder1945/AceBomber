using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class RocketSwitcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject player;    
    [SerializeField] private GameObject crosshair;
    [SerializeField] private EndGameScreenHandler endGameScreenHandler;

    private GameObject camOfflinePanel;

    public static List<GameObject> activeRockets = new List<GameObject>();
    private PlayerInputActions inputActions;
    public static GameObject activeRocket;
    public static bool isSwitching = false;

    void Awake()
    {
        isSwitching = false;

        activeRockets.Clear();

        activeRockets.Add(player);

        activeRocket = player;

        camOfflinePanel = GameObject.FindGameObjectWithTag("OfflinePanel").transform.Find("Container").gameObject;

        inputActions = new PlayerInputActions();

        inputActions.Player.Rocket1.performed += ctx => SwitchRocket(0);

        inputActions.Player.Rocket2.performed += ctx => SwitchRocket(1);

        inputActions.Player.Rocket3.performed += ctx => SwitchRocket(2);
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
        for(int i = 0; i < activeRockets.Count; i++)
        {
            bool isActive = activeRockets[i].GetComponent<DroneController>().isActive;

            if (isActive)
            {
                activeRocket = activeRockets[i];

                if (activeRocket.GetComponent<ContactHandler>().isExploded)
                {
                    if(i++ == activeRockets.Count) SwitchRocket(i--);
                    else SwitchRocket(i++);
                }
            }
        }
    }

    private void SwitchRocket(int index)
    {
        if(index > activeRockets.Count || EndGameScreenHandler.isGameOver) return;

        activeRocket = activeRockets[index];

        if(activeRocket.GetComponent<DroneController>().isActive) return;

        DisablePreviousRocket();

        EnableSelectedRocket(activeRocket);

        StartCoroutine(WaitForSeconds());
    }

    private void DisablePreviousRocket()
    {
        for(int i = 0; i < activeRockets.Count; i++)
        {
            bool isActive = activeRockets[i].GetComponent<DroneController>().isActive;

            if(isActive)
            {
                activeRockets[i].GetComponent<DroneController>().isActive = false;

                activeRockets[i].GetComponent<AudioSource>().enabled = false;

                CinemachineCamera cinemachineObj = activeRockets[i].GetComponentInChildren<CinemachineCamera>();
                cinemachineObj.enabled = false;
            }
        }
    }

    private void EnableSelectedRocket(GameObject activeRocket)
    {
        activeRocket.GetComponent<DroneController>().isActive = true;

        activeRocket.GetComponent<AudioSource>().enabled = true;

        CinemachineCamera cinemachineObj = activeRocket.GetComponentInChildren<CinemachineCamera>();
        cinemachineObj.enabled = true;
    }

    private IEnumerator WaitForSeconds()
    {
        isSwitching = true;

        camOfflinePanel.SetActive(true);
        crosshair.SetActive(false);

        activeRocket.GetComponent<AudioSource>().enabled = false;

        yield return new WaitForSeconds(2f);
        
        activeRocket.GetComponent<AudioSource>().enabled = true;

        camOfflinePanel.SetActive(false);
        crosshair.SetActive(true);

        isSwitching = false;
    }

    public void HandleRocketExploded(GameObject explodedRocket)
    {
        if(EndGameScreenHandler.isGameOver) return;

        int currentIndex = activeRockets.IndexOf(explodedRocket);

        bool wasActive = explodedRocket.GetComponent<DroneController>().isActive;

        activeRockets.Remove(explodedRocket);

        if(endGameScreenHandler.CheckGameOver()) return;

        if (wasActive && currentIndex >= 0)
        {
            for (int offset = 0; offset < activeRockets.Count; offset++)
            {
                int nextIndex = (currentIndex + offset) % activeRockets.Count;

                GameObject nextRocket = activeRockets[nextIndex];

                if (nextRocket == null) continue;

                if (nextRocket.GetComponent<ContactHandler>().isExploded) continue;

                SwitchRocket(nextIndex);
                break;
            }
        }
    }
}
