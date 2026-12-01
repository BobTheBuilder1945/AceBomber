using UnityEngine;

public class RadarTarget : MonoBehaviour
{
    private TargetHealth health;

    private EnemyRocketHandler rocketHandler;
    private EnemyRocketNavigation rocketNav;

    private ContactHandler contactHandler;
    private DroneController controller;

    private bool isRegistered;

    void Awake()
    {
        if (CompareTag("Target"))
        {
            health = GetComponent<TargetHealth>();
        }
        else if (CompareTag("EnemyRocket"))
        {
            rocketHandler = GetComponent<EnemyRocketHandler>();
            rocketNav = GetComponent<EnemyRocketNavigation>();
        }
        else if (CompareTag("Player"))
        {
            contactHandler = GetComponent<ContactHandler>();
            controller = GetComponent<DroneController>();
        }
    }

    void Update()
    {
        if (CompareTag("Target"))
        {
            if (health != null && health.isDead) Unregister();
        }
        else if (CompareTag("EnemyRocket"))
        {
            if (rocketHandler == null || rocketNav == null) return;

            if (rocketHandler.isExploded)
            {
                Unregister();
            }
            else if (rocketNav.isLaunched)
            {
                Register();
            }
        }
        else if (CompareTag("Player"))
        {
            if (!controller.isActive)
            {
                Register();
            }
            else
            {
                Unregister();
            }

            if (contactHandler.isExploded)
            {
                Unregister();
            }
        }
    }

    void OnEnable()
    {
        if(CompareTag("Target")) Register();
    }

    void OnDisable()
    {
        Unregister();
    }

    private void Register()
    {
        if (isRegistered) return;

        Radar.Targets.Add(this);
        isRegistered = true;
    }

    private void Unregister()
    {
        if (!isRegistered) return;

        Radar.Targets.Remove(this);
        isRegistered = false;
    }
}
