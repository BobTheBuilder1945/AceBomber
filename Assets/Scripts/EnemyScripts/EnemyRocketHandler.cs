using UnityEngine;

public class EnemyRocketHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem explosion;
    [SerializeField] private EnemyRocketNavigation rocketNavigation;

    [Header("Settings")]
    [SerializeField] private float explosionDistance = 2f;

    private GameObject target;
    private ContactHandler contactHandler;
    private TargetHealth targetHealth;
    public bool isExploded;
    private Vector3 relativePos;

    void Start()
    {
        targetHealth = GameObject.FindGameObjectWithTag("Target").GetComponent<TargetHealth>();
    }

    void Update()
    {
        if(isExploded) return;

        target = rocketNavigation.targetRocket;

        contactHandler = target.GetComponent<ContactHandler>();

        float distance = Vector3.Distance(transform.position, target.transform.position);

        if(distance <= explosionDistance)
        {
            ExplodeEnemy();
        }

        relativePos = gameObject.transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        ExplodeEnemy();
    }

    public void ExplodeEnemy()
    {
        if(isExploded) return;

        isExploded = true;

        ParticleSystem instance = Instantiate(explosion, transform.position, transform.rotation);
        instance.transform.localScale = Vector3.one * 3f;

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionDistance);

        foreach(Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                contactHandler.Explode();
            }

            if (hit.CompareTag("Target"))
            {
                if(targetHealth.isDead) return;

                targetHealth.Die(relativePos);
            }

            if (hit.CompareTag("EnemyRocket"))
            {
                hit.GetComponent<EnemyRocketHandler>().ExplodeEnemy();
            }
        }

        gameObject.SetActive(false);
    }

    public void Reset()
    {
        isExploded = false;
    }
}
