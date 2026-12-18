using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private Transform attackPoint; //arrastar o objeto attackpoint
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackRate = 2f; //quantos ataques por segundo
    [SerializeField] private LayerMask enemyLayers; //arrastar a layer do inimigo

    [Header("Animation")]
    [SerializeField] private string firstPunchAnim = "Punch1";
    [SerializeField] private string secondPunchAnim = "Punch2";
    [SerializeField] private float attackAnimDuration = 0.5f;

    private PlayerMovement playerMovement;
    private float nexAttackTime = 0f;
    private bool useFirstPunch = true;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if(Time.time >= nexAttackTime)
        {
            if (Input.GetMouseButtonDown(0)) //botão esquerdo do mouse
            {
                Attack();
                float cooldown = attackRate > 0f ? 1f / attackRate : 0.5f;
                nexAttackTime = Time.time + cooldown;
            }
        }
    }

    private void Attack()
    {
        if (playerMovement != null)
        {
            string chosenAnim = useFirstPunch ? firstPunchAnim : secondPunchAnim;
            useFirstPunch = !useFirstPunch;
            playerMovement.PlayAttackAnimation(chosenAnim, attackAnimDuration);
        }

        if (attackPoint == null) return;

        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider enemy in hitEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
    }

    public void Start()
    {
        
    }


    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
