using UnityEngine;

public class TargetHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CapsuleCollider capCollider;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody[] rigidbodies;
    [SerializeField] private Collider[] colliders;
    [SerializeField] private RadarTarget radarTarget;
    

    [Header("Settings")]
    [SerializeField] private float explosionForce = 20f;

    public bool isDead = false;

    void Start()
    {
        radarTarget.enabled = true;
        
        foreach(Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach(Collider collider in colliders)
        {
            collider.enabled = false;
        }
    }

    public void Die(Vector3 relativePos)
    {
        isDead = true;
        
        capCollider.enabled = false;
        animator.enabled = false;

        foreach(Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            Vector3 forwardDirection = transform.position - relativePos;

            Vector3 forceDirection = (forwardDirection + Vector3.up * 3f).normalized;
            rb.AddForce(forceDirection * explosionForce, ForceMode.Impulse);
        }

        foreach(Collider collider in colliders)
        {
            collider.enabled = true;
        }
    }
}
