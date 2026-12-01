using UnityEngine;

public class TutorialHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject tutorialPanel;

    public static bool isTutorialActive = false;

    private const string TutorialKey = "TutorialCompleted";

    private void Start()
    {
        bool tutorialCompleted = PlayerPrefs.GetInt(TutorialKey, 0) == 1;

        isTutorialActive = !tutorialCompleted;

        if(!tutorialCompleted)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            Time.timeScale = 0;
        }

        tutorialPanel.SetActive(!tutorialCompleted);
    }

    public void CloseTutorial()
    {
        PlayerPrefs.SetInt(TutorialKey, 1);
        PlayerPrefs.Save();

        tutorialPanel.SetActive(false);

        isTutorialActive = false;

        Time.timeScale = 1;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
