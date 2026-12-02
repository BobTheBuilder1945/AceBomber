using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class EnemyArtilleryHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject rocket;

    [Header("Settings")]
    [SerializeField] private Vector3 offset = new Vector3(50f, 0f, 0f);
    [SerializeField] private float fovRadius = 100f;

    private Vector3 spawnPoint;
    private Quaternion originalRot;

    private EnemyRocketHandler rocketHandler;
    private EnemyRocketNavigation rocketNavigation;

    private bool isRespawning = false;

    void Awake()
    {
        spawnPoint = rocket.transform.position;
        originalRot = rocket.transform.rotation;

        rocketHandler = rocket.GetComponent<EnemyRocketHandler>();

        rocketNavigation = rocket.GetComponent<EnemyRocketNavigation>();
    }

    void Update()
    {

        if (!isRespawning && rocketHandler.isExploded && rocketNavigation.isLaunched)
        {
            StartCoroutine(RespawnRocket());
        }

        if (isRespawning) return;

        Collider[] hits = Physics.OverlapSphere(transform.position + offset, fovRadius);

        foreach(Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                rocket.GetComponent<EnemyRocketNavigation>().isLaunched = true;
            }
        }
    }

    private IEnumerator RespawnRocket()
    {
        isRespawning = true;

        rocket.SetActive(false);

        yield return new WaitForSeconds(5f);

        rocket.transform.position = spawnPoint;

        rocket.transform.rotation = originalRot;

        rocketHandler.Reset();
        rocketNavigation.Reset();

        rocket.SetActive(true);

        isRespawning = false;
    }

    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.red;

    //     Gizmos.DrawWireSphere(
    //         transform.position + offset,
    //         fovRadius
    //     );
    // }
}
