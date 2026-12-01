using UnityEngine;

public class ToggleTutorial : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject tutorialPanel;

    public void OpenTutorial()
    {
        tutorialPanel.SetActive(true);
    }

    public void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
    }
}
