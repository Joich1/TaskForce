using UnityEngine;

public class LockOnSystem : MonoBehaviour
{
   [Header("Lock-On Settings")]
   [SerializeField] private float lockOnRadius = 15f;
   [SerializeField] private LayerMask enemyLayer;
   [SerializeField] ThirdPersonCamera cameraRig;
   [SerializeField] private float cameraLookSpeed = 10f;
   [SerializeField] private float targetHeightOffset = 1f;

   [Header("Indicator Ui")]
   [SerializeField] private RectTransform lockOnIndicator;
   [SerializeField] private Vector2 indicatorOffset = Vector2.zero;

   public Transform currentTarget { get; private set; }

   private Camera mainCam;

   private void Start()
    {
        mainCam = Camera.main;
        if(cameraRig == null)
        {
            cameraRig = mainCam.GetComponentInParent<ThirdPersonCamera>();
        }

        SetIndicatorVisible(false);
    }

    private void Update()
    {
        
    }


    private void FindNearestEnemy()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, lockOnRadius, enemyLayer);

        Transform closest = null;

        float shortesDistances = Mathf.Infinity;

        foreach(Collider enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if(dist < shortesDistances)
            {
                shortesDistances = dist;
                closest = enemy.transform;
            }
        }

        currentTarget = closest;
    }
    private void SetIndicatorVisible(bool visible)
    {
        
    }
}
