using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private Transform attackPoint; //arrastar o objeto attackpoint
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackRate = 0.5f; //quantos ataques por segundo
    [SerializeField] private LayerMask enemyLayers; //arrastar a layer do inimigo

    private float nexAttackTime = 0f;

    private void Update()
    {
        if(Time.time >= nexAttackTime)
        {
            if (Input.GetMouseButtonDown(0)) //botão esquerdo do mouse
            {
                Attack();
                nexAttackTime = Time.time + attackRate;
            }
        }
    }

    private void Attack()
    {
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