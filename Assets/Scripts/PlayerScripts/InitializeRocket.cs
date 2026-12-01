using Unity.Cinemachine;
using UnityEngine;

public class InitializeRocket : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioSource audioSource;
    
    private CinemachineCamera cinemachineObj;

    void Awake()
    {
        audioSource.enabled = false;

        cinemachineObj = gameObject.GetComponentInChildren<CinemachineCamera>();
        cinemachineObj.enabled = false;
    }

    void OnEnable()
    {
        RocketManager.rockets.Add(gameObject);
        
        RocketSwitcher.activeRockets.Add(gameObject);

        gameObject.GetComponent<ActiveRocketHandler>().isAddedRocket = true;
    }

    void OnDisable()
    {
        RocketManager.rockets.Remove(gameObject);
    }
}
