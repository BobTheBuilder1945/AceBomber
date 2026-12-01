using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResolutionHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    private readonly Vector2Int[] resolutions =
    {
        new Vector2Int(3840, 2160),
        new Vector2Int(1920, 1080)
    };

    private void Start()
    {
        resolutionDropdown.ClearOptions();
        
        resolutionDropdown.AddOptions(new List<string>
        {
            "3840 x 2160",
            "1920 x 1080"
        });

        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        int currentIndex = Screen.width >= 3000 ? 0 : 1;

        resolutionDropdown.SetValueWithoutNotify(currentIndex);
        resolutionDropdown.RefreshShownValue();
    }

    public void SetResolution(int index)
    {
        if (index < 0 || index >= resolutions.Length)
            return;

        int width = resolutions[index].x;
        int height = resolutions[index].y;

        Screen.SetResolution(width, height, Screen.fullScreenMode);
    }

    private void OnDestroy()
    {
        resolutionDropdown.onValueChanged.RemoveListener(SetResolution);
    }
}
