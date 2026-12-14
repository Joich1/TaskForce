using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 6f;
    [SerializeField] private float runSpeed = 12f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Third Person Camera")]
    [SerializeField] private Transform CameraTransform; //arastar a main camera pra aqui
    [SerializeField] private float turSmoothTime = 0.12f;

    private CharacterController controller;
    private Vector3 velocty;
    private float SmoothVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        //não lembro
        /*if (CameraTransform == null)
        {
            CameraTransform = Camera.main.transform;
        }*/
    }

    private void Update()
    {
        
    }


}
