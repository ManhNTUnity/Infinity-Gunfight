using UnityEngine;

public class EnemyHealth : Entity_Health
{
    private Enemy_Stat enemy_Stat;
    private NPC.NPCController npcController; // ✅ Thêm reference đến NPCController
    
    protected override void Awake()
    {
        base.Awake();
        enemy_Stat = GetComponent<Enemy_Stat>();
        npcController = GetComponent<NPC.NPCController>(); // ✅ Lấy NPCController component
    }
    
    // ✅ OVERRIDE DIE() ĐỂ GỌI NPCCONTROLLER KHI CHẾT
    protected override void Die()
    {
        // ✅ Kiểm tra nếu đã chết thì return
        if (isDead)
        {
            Debug.LogWarning($"{gameObject.name}: Die() called but already dead!");
            return;
        }
        
        // ✅ Gọi base.Die() để set isDead = true
        base.Die();
        
        // ✅ Gọi NPCController để chuyển sang state Dead và xử lý respawn
        if (npcController != null)
        {
            Debug.Log($"{gameObject.name}: Enemy died, calling HandleDeath()");
            npcController.HandleDeath(); // ← Chuyển sang Dead state, sẽ respawn sau 3s
        }
        else
        {
            Debug.LogError($"{gameObject.name}: NPCController not found! Cannot trigger death state.");
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Bullet_Player playerBullet = collision.GetComponent<Bullet_Player>();
            if (playerBullet != null)
            {
                int damage = Mathf.RoundToInt(playerBullet.damage);
                
                // ✅ Play damage VFX
                if (entityVFX != null)
                {
                    entityVFX.PlayOnDamageVfx();
                }
                
                // ✅ Tính damage qua Enemy_Stat
                float finalDamage = enemy_Stat != null 
                    ? enemy_Stat.GetDamageBullet(damage) 
                    : damage;
                
                Debug.Log($"{gameObject.name}: Took {finalDamage} damage (raw: {damage}). Current HP: {currentHealth}");
                
                // ✅ Giảm máu
                ReduceHealth(finalDamage);
                
                // ✅ Destroy bullet
                Destroy(collision.gameObject);
            }
        }

        if(collision.CompareTag("Bomb"))
        {
            Object_bomb bombPlayer = collision.GetComponent<Object_bomb>();
            if (bombPlayer != null)
            {
                int damage = Mathf.RoundToInt(bombPlayer.damageBomb);

                // ✅ Play damage VFX
                if (entityVFX != null)
                {
                    entityVFX.PlayOnDamageVfx();
                }

                // ✅ Tính damage qua Enemy_Stat
                float finalDamage = enemy_Stat != null
                    ? enemy_Stat.GetDamageBullet(damage)
                    : damage;

                // ✅ Giảm máu
                ReduceHealth(finalDamage);
            }
        }
    }
}
