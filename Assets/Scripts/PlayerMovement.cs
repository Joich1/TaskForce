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

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private CharacterController controller;
    private Vector3 velocity;
    private float turnSmoothVelocity;
    private string currentAnim;
    private float attackAnimTime;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        // Se esquecer de arrastar no Inspector, pega a Main Camera automaticamente
        if (CameraTransform == null && Camera.main != null)
        {
            CameraTransform = Camera.main.transform;
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        bool isShiftHeld = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.T))
        {
            RestartLevel();
        }

        // Mudar isso depois, não deixe ele pular infinitamente
        if (Input.GetKeyDown(KeyCode.Space) /* && controller.isGrounded */)
        {
            velocity.y = Mathf.Sqrt(-2f * gravity * jumpHeight);
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 inputDirection = new Vector3(moveX, 0f, moveZ);

        bool isMoving = inputDirection.sqrMagnitude > 0.01f;
        bool isRunning = isShiftHeld && isMoving;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        Vector3 moveDirection = Vector3.zero;
        if (isMoving)
        {
            // isso é pra fazer o player se mover na direção da camera, e não na direção do mundo
            //Atan2 retorna o ângulo em radianos entre o eixo x e o ponto (x, y) no plano cartesiano.
            //Rad2deg converte radianos para graus
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + CameraTransform.eulerAngles.y;

            // SmoothDampAngle suaviza a rotação do player para que ele não gire instantaneamente, mas sim de forma mais natural
            // eulerAngles retorna a rotação do objeto em graus, e não em radianos
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turSmoothTime);

            // Aplica a rotação no corpo do player
            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);

           // Gira o corpo do player suavemente para o ângulo calculado
            // quarternion.Euler cria uma rotação a partir de ângulos em graus
            //normalized normaliza o vetor, ou seja, faz com que ele tenha magnitude 1, para que a velocidade do player não seja afetada pela direção do movimento
            moveDirection = (Quaternion.Euler(0f, smoothAngle, 0f) * Vector3.forward).normalized;
        }

        if(Time.time >= attackAnimTime)
        {
            if(isRunning)
            {
                PlayAnimation("Run");
            }
            else if(isMoving)
            {
                PlayAnimation("Walk");
            }
            else
            {
                PlayAnimation("Idle");
            }
        }

        controller.Move(moveDirection * currentSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    //primeiro cria as variaveis animName e transitionTime dps faz crossFade da animação, depois puxa o animação atual para a variavel currentAnim, para que não fique repetindo a animação
    public void PlayAnimation(string animName, float transitionTime = 0.2f)
    {
        if (animator == null || currentAnim == animName) return;

        animator.CrossFade(animName, transitionTime);
        currentAnim = animName;
    }
    
    //primeiro cria as variaveis curentAnim e transition dps faz crossFade da animação, depois puxa o animação atual para a variavel currentAnim, para que não fique repetindo a animação
    public void PlayAttackAnimation(string animAtual, float transition)
    {
        if (animator == null) return;

        animator.CrossFade(animAtual, 0.05f, 0, 0f);
        currentAnim = animAtual;
        attackAnimTime = Time.time + transition;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
