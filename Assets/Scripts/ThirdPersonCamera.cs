using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, 0f);
    [SerializeField] private float mouseSensitivity = 150f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 60f;

    [Header("Camera Collision")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float defaultDistance = 4f;
    [SerializeField] private float minDistance = 0.6f;
    [SerializeField] private float collisionRadius = 0.6f;
    [SerializeField] private float collisionSmooth = 15f;
    [SerializeField] private LayerMask CollisionLayers;

    [Header("Lock-On")]
    [SerializeField] private LockOnSystem lockOn;

    public bool IsMenuOpen { get; set; }

    private float yaw;
    private float pitch;
    private float currentDistance;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        currentDistance = defaultDistance;

        if(cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if(lockOn == null && target != null)
        {
            lockOn = target.GetComponent<LockOnSystem>();
        }
    }

    private void LateUpdate()
    {
        if(target == null) return;

        bool isLockedOn = lockOn != null && lockOn.CurrentTarget != null;

        if (!isLockedOn)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            yaw += mouseX;
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        transform.position = target.position + offset;

        HandlecameraCollision();
    }

    private void HandlecameraCollision()
    {
        if(cameraTransform == null) return;

        //começa falando que não tem parede pra colidir
        float targetDistance = defaultDistance;

        //direção saindo da camerapivot pra tras (-transform.forward)
        Vector3 direction = -transform.forward;

        if(Physics.SphereCast(transform.position, collisionRadius, direction, out RaycastHit hit, defaultDistance, CollisionLayers))
        {
            targetDistance = Mathf.Clamp(hit.distance, minDistance, defaultDistance);
        }

        currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * collisionSmooth);

        cameraTransform.localPosition = new Vector3(0f, 0f, -currentDistance);
    }

    public void SetLookAngle(float newYaw, float newPitch)
    {
        yaw = newYaw;
        pitch = Mathf.Clamp(newPitch, minPitch, maxPitch);
    }

}
