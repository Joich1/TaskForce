using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private Transform attackPoint; //arrastar o objeto attackpoint
    [SerializeField] private float attackRange = 2f;

    private void Update()
    {
        
    }

    private void Attack()
    {
        
    }
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}