using UnityEngine;

public class LockOnSystem : MonoBehaviour
{
    [Header("Lock-On Settings")]
    [SerializeField] private float lockOnRadius = 15f;
    [SerializeField] private LayerMask enemyLayers; // Arrastar a layer Enemy
    [SerializeField] private ThirdPersonCamera cameraRig; // Arrastar o CameraPivot (com ThirdPersonCamera)
    [SerializeField] private float cameraLookSpeed = 10f;
    [SerializeField] private float targetHeightOffset = 1f; // Altura aproximada do peito/cabeça do inimigo

    [Header("DS3 Indicator UI")]
    [SerializeField] private RectTransform lockOnIndicator; // Arrastar a imagem da bolinha do Canvas
    [SerializeField] private Vector2 indicatorOffset = Vector2.zero;

    // Encapsulamento: outros scripts leem o alvo, mas só o LockOnSystem altera
    public Transform CurrentTarget { get; private set; }

    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;

        if (cameraRig == null && mainCam != null)
        {
            cameraRig = mainCam.GetComponentInParent<ThirdPersonCamera>();
        }

        SetIndicatorVisible(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetMouseButtonDown(2))
        {
            if (CurrentTarget != null)
            {
                ClearTarget();
            }
            else
            {
                FindNearestEnemy();
            }
        }

        if (CurrentTarget != null)
        {
            float distance = Vector3.Distance(transform.position, CurrentTarget.position);
            if (!CurrentTarget.gameObject.activeInHierarchy || distance > lockOnRadius * 1.3f)
            {
                ClearTarget();
                return;
            }

            RotateCameraTowardsTarget();
            UpdateIndicator();
        }
        else
        {
            SetIndicatorVisible(false);
        }
    }

    private void FindNearestEnemy()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, lockOnRadius, enemyLayers);

        Transform closest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (Collider enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                closest = enemy.transform;
            }
        }

        CurrentTarget = closest;
    }

    private void RotateCameraTowardsTarget()
    {
        if (cameraRig == null || CurrentTarget == null) return;

        Vector3 targetPos = CurrentTarget.position + Vector3.up * targetHeightOffset;
        Vector3 direction = (targetPos - cameraRig.transform.position).normalized;

        Quaternion desiredRot = Quaternion.LookRotation(direction);
        Quaternion currentRot = cameraRig.transform.rotation;
        Quaternion smoothRot = Quaternion.Slerp(currentRot, desiredRot, cameraLookSpeed * Time.deltaTime);

        Vector3 euler = smoothRot.eulerAngles;
        float pitch = euler.x > 180f ? euler.x - 360f : euler.x; // Converte 0..360 para -180..180 pro Clamp funcionar
        cameraRig.SetLookAngles(euler.y, pitch);
    }

    private void UpdateIndicator()
    {
        if (lockOnIndicator == null) return;

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null || CurrentTarget == null)
        {
            SetIndicatorVisible(false);
            return;
        }

        Vector3 worldPoint = CurrentTarget.position + Vector3.up * targetHeightOffset;
        Vector3 screenPoint = mainCam.WorldToScreenPoint(worldPoint);

        // Se o inimigo estiver atrás da câmera, esconde a bolinha
        if (screenPoint.z < 0f)
        {
            SetIndicatorVisible(false);
            return;
        }

        SetIndicatorVisible(true);
        lockOnIndicator.position = new Vector2(screenPoint.x, screenPoint.y) + indicatorOffset;
    }

    private void SetIndicatorVisible(bool visible)
    {
        if (lockOnIndicator != null && lockOnIndicator.gameObject.activeSelf != visible)
        {
            lockOnIndicator.gameObject.SetActive(visible);
        }
    }

    public void ClearTarget()
    {
        CurrentTarget = null;
        SetIndicatorVisible(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, lockOnRadius);
    }
}
