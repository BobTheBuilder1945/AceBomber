using System.Collections;
using UnityEngine;

public class EndGameScreenHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TargetHealth targetHealth;
    [SerializeField] private GameObject missionPassPanel;
    [SerializeField] private GameObject missionFailPanel;

    public static bool isGameOver = false;

    void Awake()
    {
        isGameOver = false;
    }

    void Update()
    {
        CheckGameOver();
    }

    public bool CheckGameOver()
    {
        if(isGameOver) return true;

        if(RocketSwitcher.activeRockets.Count == 0 || targetHealth.isDead)
        {
            isGameOver = true;

            StartCoroutine(WaitForSeconds());
        }

        return isGameOver;
    }

    private IEnumerator WaitForSeconds()
    {
        yield return new WaitForSeconds(2f);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        if(targetHealth.isDead)
        {
            missionPassPanel.SetActive(true);
        }
        else
        {
            missionFailPanel.SetActive(true);
        }
    }
}
