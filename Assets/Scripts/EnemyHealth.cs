using Unity.VisualScripting;
using UnityEngine;

public class EnemyHealth : HealthController, IDamageAble
{

    public EnemyAI enemyAI;

    [SerializeField] private int heal = 11;
    [SerializeField] private PlayerHealth player;
    private void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();
    }
    public void TakeDamage(int damage)
    {
        UpdateHealth(damage);

        enemyAI.TookDamage();
       

        if (health <= 0f)
        {
            RemoveFromList();
            Invoke(nameof(DestroyEnemy), 0.2f);
        }
    }

    private void DestroyEnemy()
    {
        HealPlayer();
        Destroy(this.gameObject);
    }

    public void RemoveFromList()
    {
        if (transform.parent.parent.GetComponent<InteractionUI>() != null) {
            Debug.Log("transform.parent.GetComponent<InteractionUI>() != null");
            transform.parent.parent.GetComponent<InteractionUI>().RemoveFromEnemyList(gameObject);
        }
    }

    private void HealPlayer()
    {
        if (player != null)
        {
            player.UpdateHealth(-heal);
        }
    }
}
