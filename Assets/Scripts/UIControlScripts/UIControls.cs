using UnityEngine;

public class UIControls : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject settingsPanel;
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }
}
