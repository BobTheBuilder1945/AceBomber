using UnityEngine;

public class LevelSelect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject levelSelectPanel;

    public void OpenSceneLoader()
    {
        levelSelectPanel.SetActive(true);
    }

    public void CloseSceneLoader()
    {
        levelSelectPanel.SetActive(false);
    }
}
