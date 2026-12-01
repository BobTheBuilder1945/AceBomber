using UnityEngine;

public class TargetNavigation : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 3f;
    Quaternion targetRot;
    private bool isRotating = false;

    void Update()
    {
        if(!isRotating) return;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

        if(Quaternion.Angle(transform.rotation, targetRot) < 0.1f)
        {
            transform.rotation = targetRot;
            isRotating = false;
        }
    }
    public void Rotate()
    {
        isRotating = true;
        targetRot = Quaternion.Euler(0f, transform.eulerAngles.y + 180f, 0f);
    }
}
