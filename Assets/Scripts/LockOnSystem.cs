using UnityEngine;

public class LockOnSystem : MonoBehaviour
{
    [Header("Lock-On Settings")]
    [SerializeField] private float lockOnRadius = 15f; // Distância máxima (em metros) para achar um inimigo
    [SerializeField] private LayerMask enemyLayers; // Filtro para detectar SÓ objetos na layer Enemy (ignora chão, parede, etc.)
    [SerializeField] private ThirdPersonCamera cameraRig; // Referência para o script da câmera (no CameraPivot)
    [SerializeField] private float cameraLookSpeed = 10f; // Velocidade com que a câmera gira para encarar o alvo
    [SerializeField] private float targetHeightOffset = 1f; // Sobe a mira 1 metro (para mirar no peito/cabeça e não no pé)

    [Header("DS3 Indicator UI")]
    [SerializeField] private RectTransform lockOnIndicator; // A bolinha branca do Canvas que aparece em cima do inimigo
    [SerializeField] private Vector2 indicatorOffset = Vector2.zero; // Ajuste fino da posição da bolinha na tela, se precisar

    // Encapsulamento (POO): qualquer script pode LER quem é o alvo (get),
    // mas SÓ este script pode MUDAR o alvo (private set)
    public Transform CurrentTarget { get; private set; }

    private Camera mainCam; // Guarda a câmera principal para converter posição 3D em posição 2D na tela

    private void Start()
    {
        mainCam = Camera.main;

        // Se esquecer de arrastar o cameraRig no Inspector, tenta achar sozinho nos pais da câmera
        if (cameraRig == null && mainCam != null)
        {
            cameraRig = mainCam.GetComponentInParent<ThirdPersonCamera>();
        }

        // Começa com a bolinha escondida, já que não tem nenhum inimigo travado ainda
        SetIndicatorVisible(false);
    }

    private void Update()
    {
        // Apertou Q ou o botão do meio (rodinha) do mouse
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetMouseButtonDown(2))
        {
            if (CurrentTarget != null)
            {
                // Se já estava travado em alguém, destrava
                ClearTarget();
            }
            else
            {
                // Se não estava travado, procura o inimigo mais próximo
                FindNearestEnemy();
            }
        }

        // Se temos um alvo travado neste momento:
        if (CurrentTarget != null)
        {
            // Calcula a distância entre o player e o inimigo
            float distance = Vector3.Distance(transform.position, CurrentTarget.position);

            // Se o inimigo foi destruído/desativado OU fugiu para muito longe, destrava sozinho
            if (!CurrentTarget.gameObject.activeInHierarchy || distance > lockOnRadius * 1.3f)
            {
                ClearTarget();
                return;
            }

            // Gira a câmera na direção do inimigo e atualiza a bolinha na tela
            RotateCameraTowardsTarget();
            UpdateIndicator();
        }
        else
        {
            // Garante que a bolinha fique desligada quando não houver alvo
            SetIndicatorVisible(false);
        }
    }

    private void FindNearestEnemy()
    {
        // Cria uma esfera invisível ao redor do player e pega todos os colliders da layer Enemy dentro dela
        Collider[] enemies = Physics.OverlapSphere(transform.position, lockOnRadius, enemyLayers);

        Transform closest = null;
        float shortestDistance = Mathf.Infinity; // Começa com "infinito" para qualquer inimigo ser menor na primeira comparação

        // Passa por cada inimigo encontrado dentro da esfera
        foreach (Collider enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);

            // Se este inimigo estiver mais perto que o anterior, ele vira o novo favorito
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                closest = enemy.transform;
            }
        }

        // Define o inimigo mais próximo como alvo atual (se não achou ninguém, continua null)
        CurrentTarget = closest;
    }

    private void RotateCameraTowardsTarget()
    {
        if (cameraRig == null || CurrentTarget == null) return;

        // Ponto exato no mundo para onde a câmera deve olhar (posição do inimigo + altura do peito)
        Vector3 targetPos = CurrentTarget.position + Vector3.up * targetHeightOffset;

        // Vetor de direção saindo da câmera até o inimigo
        Vector3 direction = (targetPos - cameraRig.transform.position).normalized;

        // Transforma essa direção em uma rotação (Quaternion)
        Quaternion desiredRot = Quaternion.LookRotation(direction);
        Quaternion currentRot = cameraRig.transform.rotation;

        // Suaviza o giro da câmera entre a rotação atual e a desejada (Slerp)
        Quaternion smoothRot = Quaternion.Slerp(currentRot, desiredRot, cameraLookSpeed * Time.deltaTime);

        // Extrai os ângulos X (pitch) e Y (yaw) para mandar pro ThirdPersonCamera
        Vector3 euler = smoothRot.eulerAngles;

        // Na Unity, ângulos negativos vêm como 350° em vez de -10°. Isso converte para -180..180 pro Clamp funcionar
        float pitch = euler.x > 180f ? euler.x - 360f : euler.x;

        // Entrega os ângulos pro script da câmera (singular, igual está no seu ThirdPersonCamera)
        cameraRig.SetLookAngle(euler.y, pitch);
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

        // Pega o ponto 3D no peito do inimigo e converte para coordenadas 2D (pixels) da tela
        Vector3 worldPoint = CurrentTarget.position + Vector3.up * targetHeightOffset;
        Vector3 screenPoint = mainCam.WorldToScreenPoint(worldPoint);

        // screenPoint.z < 0 significa que o inimigo está ATRÁS da câmera; esconde a bolinha para não bugar na tela
        if (screenPoint.z < 0f)
        {
            SetIndicatorVisible(false);
            return;
        }

        SetIndicatorVisible(true);
        lockOnIndicator.position = new Vector2(screenPoint.x, screenPoint.y) + indicatorOffset;
    }

    // Método auxiliar para ligar/desligar o GameObject da bolinha só quando o estado mudar
    private void SetIndicatorVisible(bool visible)
    {
        if (lockOnIndicator != null && lockOnIndicator.gameObject.activeSelf != visible)
        {
            lockOnIndicator.gameObject.SetActive(visible);
        }
    }

    // Limpa o alvo e esconde a bolinha
    public void ClearTarget()
    {
        CurrentTarget = null;
        SetIndicatorVisible(false);
    }

    // Desenha o círculo azul claro no editor quando o Player estiver selecionado (só para visualizar o alcance)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, lockOnRadius);
    }
}
