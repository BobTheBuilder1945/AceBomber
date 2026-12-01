using UnityEngine;

public class EnemyRocketNavigation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;

    [Header("Settings")]
    [SerializeField] private float speed = 30f;
    [SerializeField] private float rotationSpeed = 30f;
    public bool isLaunched = false;
    [HideInInspector] public GameObject targetRocket;
    private Vector3 targetRocketPos;
    private float closestDistance = Mathf.Infinity;

    void Start()
    {
        rb.isKinematic = true;
        rb.useGravity = false;

        targetRocket = RocketSwitcher.activeRocket;
    }

    void Update()
    {
        if(isLaunched) gameObject.layer = LayerMask.NameToLayer("ThermalObjects");

        closestDistance = Mathf.Infinity;

        for(int i = 0; i < RocketSwitcher.activeRockets.Count; i++)
        {
            float d = Vector3.Distance(transform.position, RocketSwitcher.activeRockets[i].transform.position);

            if(d < closestDistance)
            {
                closestDistance = d;
                targetRocket = RocketSwitcher.activeRockets[i];

                targetRocketPos = targetRocket.transform.position;
            }
        }
    }

    void FixedUpdate()
    {
        if(!isLaunched) return;

        rb.isKinematic = false;
        rb.useGravity = true;

        //rotation
        Vector3 direction = targetRocketPos - transform.position;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(newRotation);

        rb.linearVelocity = newRotation * Vector3.forward * speed;
    }

    public void Reset()
    {
        isLaunched = false;

        targetRocket = RocketSwitcher.activeRocket;

        closestDistance = Mathf.Infinity;
    }
}
