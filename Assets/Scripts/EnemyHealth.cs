using UnityEngine;

public class EnemyHealth : Health
{
    protected override void Die()
    {
        base.Die();

        // aqui no futuro vamos dar xp pro player
        Destroy(gameObject);
    }
}
