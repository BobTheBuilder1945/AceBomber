using System.Collections.Generic;
using UnityEngine;

public class Radar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform radarContainer;
    [SerializeField] private GameObject targetBlipPrefab;
    [SerializeField] private GameObject rocketBlipPrefab;
    [SerializeField] private GameObject playerBlipPrefab;

    [Header("Settings")]
    [SerializeField] private float radarRange = 50f;
    [SerializeField] private float radarRadius = 100f;

    public static List<RadarTarget> Targets = new();

    private List<GameObject> blips = new();

    private GameObject blipPrefab;

    private GameObject player;

    void Awake()
    {
        Targets.Clear();
    }

    void Update()
    {
        player = RocketSwitcher.activeRocket;
        foreach (var b in blips) Destroy(b);

        blips.Clear();

        foreach (var target in Targets)
        {
            Vector3 offset = target.transform.position - player.transform.position;

            offset = Quaternion.Euler(0, -player.transform.eulerAngles.y, 0) * offset;

            offset.y = 0;

            if (offset.magnitude > radarRange) continue;

            float distance = offset.magnitude;

            Vector2 radarPos = new Vector2(offset.x, offset.z);

            radarPos = radarPos / radarRange * radarRadius;

            if(target.CompareTag("Target")) blipPrefab = targetBlipPrefab;
            else if(target.CompareTag("EnemyRocket")) blipPrefab = rocketBlipPrefab;
            else if(target.CompareTag("Player")) blipPrefab = playerBlipPrefab;

            GameObject blip = Instantiate(blipPrefab, radarContainer);

            RectTransform rect = blip.GetComponent<RectTransform>();
            rect.anchoredPosition = radarPos;

            //rotate blip
            // Vector2 directionToCenter = -radarPos;
            // float angle = Vector2.SignedAngle(Vector2.up, directionToCenter);

            float relativeYaw = target.transform.eulerAngles.y - player.transform.eulerAngles.y;
            rect.localRotation = Quaternion.Euler(0, 0, -relativeYaw);

            blips.Add(blip);
        }
    }
}
