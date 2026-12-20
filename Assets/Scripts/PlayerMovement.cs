using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 6f;
    [SerializeField] private float runSpeed = 12f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Third Person Camera")]
    [SerializeField] private Transform CameraTransform; // Arrastar a Main Camera (ou CameraPivot) pra aqui
    [SerializeField] private float turSmoothTime = 0.12f;

    private CharacterController controller;
    private LockOnSystem lockOn;
    private Vector3 velocity;
    private float turnSmoothVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        lockOn = GetComponent<LockOnSystem>();
    }

    private void Start()
    {
        // Se esquecer de arrastar no Inspector, pega a Main Camera automaticamente
        if (CameraTransform == null && Camera.main != null)
        {
            CameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        bool Shifited = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.T))
        {
            RestartLevel();
        }

        // Só pula quando estiver encostando no chão
        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(-2f * gravity * jumpHeight);
        }

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = new Vector3(moveX, 0f, moveZ);

        bool isMoving = inputDirection.sqrMagnitude > 0.01f;
        bool isRunning = Shifited && isMoving;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        bool isLockedOn = lockOn != null && lockOn.CurrentTarget != null;
        Vector3 moveDirection = Vector3.zero;

        if(isLockedOn)
        {
            //
            Vector3 lookDir = lockOn.CurrentTarget.position - transform.position;
            lookDir.y = 0f;

            if(lookDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 15f * Time.deltaTime);
            }

            if (isMoving)
            {
                Vector3 camForward = CameraTransform.forward;
                Vector3 camRight = CameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDirection = (camForward * inputDirection.z + camRight * inputDirection.x).normalized;
            }
        }
        else if (isMoving)
        {
            // isso é pra fazer o player se mover na direção da camera, e não na direção do mundo
            // Atan2 retorna o ângulo em radianos entre o eixo x e o ponto (x, y) no plano cartesiano.
            // Rad2deg converte radianos para graus
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + CameraTransform.eulerAngles.y;

            // SmoothDampAngle suaviza a rotação do player para que ele não gire instantaneamente, mas sim de forma mais natural
            // eulerAngles retorna a rotação do objeto em graus, e não em radianos
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turSmoothTime);

            // Aplica a rotação no corpo do player
            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);

            // Gira o corpo do player suavemente para o ângulo calculado
            // Quaternion.Euler cria uma rotação a partir de ângulos em graus
            // normalized normaliza o vetor, ou seja, faz com que ele tenha magnitude 1, para que a velocidade do player não seja afetada pela direção do movimento
            moveDirection = (Quaternion.Euler(0f, smoothAngle, 0f) * Vector3.forward).normalized;
        }

        controller.Move(moveDirection * currentSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
