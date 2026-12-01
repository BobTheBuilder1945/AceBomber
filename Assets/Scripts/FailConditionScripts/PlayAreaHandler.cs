using UnityEngine;

public class PlayAreaHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform anchor;
    [SerializeField] private GameObject warningAreaText;
    [SerializeField] private DisplayAltitude displayAltitude;

    private ContactHandler contactHandler;

    void Update()
    {
        CheckWithinArea();
    }

    private void CheckWithinArea()
    {
        if (EndGameScreenHandler.isGameOver)
        {
            warningAreaText.SetActive(false);

            return;
        }
        
        for(int i = 0; i < RocketSwitcher.activeRockets.Count; i++)
        {
            float distance = Vector3.Distance(RocketSwitcher.activeRockets[i].transform.position, anchor.position);

            contactHandler = RocketSwitcher.activeRockets[i].GetComponent<ContactHandler>();

            if((distance >= 750f || displayAltitude.groundDistance >= 200f) && !contactHandler.isExploded 
            && RocketSwitcher.activeRockets[i] == RocketSwitcher.activeRocket) 
                warningAreaText.SetActive(true);

            else warningAreaText.SetActive(false);

            if(distance >= 850f || displayAltitude.groundDistance >= 300f)
            {
                contactHandler.Explode();

                warningAreaText.SetActive(false);
            }
        }
    }
}
