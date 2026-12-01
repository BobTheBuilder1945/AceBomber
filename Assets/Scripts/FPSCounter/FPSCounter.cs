using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text fpsText;

    private float timer;
    private int frameCount;

    void Update()
    {
        frameCount++;
        timer += Time.unscaledDeltaTime;

        if (timer >= 0.5f)
        {
            float fps = frameCount / timer;
            fpsText.text = Mathf.RoundToInt(fps) + " FPS";

            frameCount = 0;
            timer = 0f;
        }
    }
}
