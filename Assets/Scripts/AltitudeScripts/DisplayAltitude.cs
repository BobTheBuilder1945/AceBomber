using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class DisplayAltitude : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask groundMask;

    private TMP_Text altitudeText;

    [HideInInspector] public float groundDistance;

    void Start()
    {
        altitudeText = GameObject.FindGameObjectWithTag("AltitudePanel").GetComponentInChildren<TMP_Text>();
    }

    void Update()
    {

        if(Physics.Raycast(RocketSwitcher.activeRocket.transform.position, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundMask))
        {
            groundDistance = hit.distance;
        }

        groundDistance = math.round(groundDistance);

        altitudeText.text = $"Altitude: {groundDistance}m";
    }
}
