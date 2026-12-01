using UnityEngine;

[System.Serializable]
public class RocketPanelGraphics
{
    public GameObject activeGraphic;
    public GameObject launchedGraphic;
    public GameObject unavailableGraphic;
}

public class RocketStateHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RocketPanelGraphics[] rocketPanels = new RocketPanelGraphics[3];

    private void Update()
    {
        UpdateRocketGraphics();
    }

    public void UpdateRocketGraphics()
    {
        for (int i = 0; i < rocketPanels.Length; i++)
        {
            RocketPanelGraphics panel = rocketPanels[i];

            bool exists = i < RocketSwitcher.activeRockets.Count && RocketSwitcher.activeRockets[i] != null;

            bool isActive = false;
            bool isLaunched = false;

            if (exists)
            {
                GameObject rocket = RocketSwitcher.activeRockets[i];

                isActive = rocket == RocketSwitcher.activeRocket;

                isLaunched = rocket.GetComponent<DroneController>().isLaunched;
            }

            panel.activeGraphic.SetActive(isActive);

            panel.launchedGraphic.SetActive(exists && !isActive && isLaunched);

            panel.unavailableGraphic.SetActive(!exists || (!isActive && !isLaunched));
        }
    }
}
