using System.Collections.Generic;
using UnityEngine;

public class RocketManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject prefab;

    public static List<GameObject> rockets = new List<GameObject>();

    public static int rocketCount = 0;

    int spawnedRocketCount = 0;

    void Awake()
    {
        rockets.Clear();

        rocketCount = 0;
    }

    void Update()
    {
        if(spawnedRocketCount == rocketCount) return;

        for(int i = spawnedRocketCount; i < rocketCount; i++)
        {
            Instantiate(prefab, spawnPoints[i].position, Quaternion.identity);

            spawnedRocketCount++;
        }

        for(int j = 0; j < rockets.Count; j++)
        {
            rockets[j].GetComponent<DroneController>().isLaunched = true;
        }
    }
}
