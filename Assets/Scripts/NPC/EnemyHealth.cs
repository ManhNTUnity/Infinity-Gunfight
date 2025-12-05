using UnityEngine;

public class EnemyHealth : Entity_Health
{
    private Enemy_Stat enemy_Stat;
    private NPC.NPCController npcController;

    [SerializeField] private bool isPlayerTeam;
    
    private const string BulletPlayerTag = "PlayerBullet";
    private const string BulletEnemyTag = "EnemyBullet";
    private const string BombObjectTag = "Bomb";
    
    private const float BulletDamage = 20f;
    
    protected override void Awake()
    {
        base.Awake();
        enemy_Stat = GetComponent<Enemy_Stat>();
        npcController = GetComponent<NPC.NPCController>(); 
    }
    
    protected override void Die()
    {
        if (isDead) return;
        
        base.Die();
        
        Debug.Log("Manh --- Check Died");
        npcController?.HandleDeath();
        if (isPlayerTeam) GameManager.Instance.killEnemyScore++;
        else GameManager.Instance.killPlayerScore++;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isPlayerTeam)
        {
            if (collision.CompareTag(BulletPlayerTag))
            {
                HandleTakeDamaged(collision, BulletDamage);
            }
        }
        else
        {
            if (collision.CompareTag(BulletEnemyTag))
            {
                HandleTakeDamaged(collision, BulletDamage);
            }
        }

        if (collision.CompareTag(BombObjectTag))
        {
            var bombPlayer = collision.GetComponent<Object_bomb>();
            
            if (!bombPlayer) return;
            
            var damage = Mathf.RoundToInt(bombPlayer.damageBomb);
            HandleTakeDamaged(collision, damage);
        }
    }

    private void HandleTakeDamaged(Collider2D collision, float damage)
    {
        entityVFX?.PlayOnDamageVfx();
                
        var finalDamage = enemy_Stat != null 
            ? enemy_Stat.GetDamageBullet(damage) 
            : damage;
                
        ReduceHealth(finalDamage);
        Destroy(collision.gameObject);
    }
}
