using UnityEngine;

public class ContactHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem explosion;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float explosionArea = 7f;

    private Camera mainCam;
    private GameObject crosshair;
    private GameObject camOfflinePanel;
    private GameObject rocketSwitcherObj;
    private RocketSwitcher rocketSwitcher;
    
    public bool isExploded = false;
    private Vector3 relativePos;

    void Start()
    {
        mainCam = Camera.main;

        crosshair = GameObject.FindGameObjectWithTag("Crosshair");

        camOfflinePanel = GameObject.FindGameObjectWithTag("OfflinePanel").transform.Find("Container").gameObject;

        rocketSwitcherObj = GameObject.FindGameObjectWithTag("Switcher");

        rocketSwitcher = rocketSwitcherObj.GetComponent<RocketSwitcher>();
    }

    void Update()
    {
        relativePos = gameObject.transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        Explode();
    }

    public void Explode()
    {
        isExploded = true;

        ParticleSystem instance = Instantiate(explosion, transform.position, transform.rotation);
        instance.transform.localScale = Vector3.one * 3f;

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionArea);
        foreach(Collider hit in hits)
        {
            if (hit.CompareTag("Target"))
            {
                hit.GetComponent<TargetHealth>().Die(relativePos);
            }
        }

        instance.Play();

        rocketSwitcher.HandleRocketExploded(gameObject);

        gameObject.SetActive(false);

        if(RocketSwitcher.activeRocket != gameObject) return;

        camOfflinePanel.SetActive(true);

        crosshair.SetActive(false);
    }
}
