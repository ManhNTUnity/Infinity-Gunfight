using UnityEngine;

public class EnemyHealth : Entity_Health
{
    private Enemy_Stat enemy_Stat;
    protected override void Awake()
    {
        base.Awake();
        enemy_Stat = GetComponent<Enemy_Stat>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Bullet_Player playerBullet = collision.GetComponent<Bullet_Player>();
            int damage = Mathf.RoundToInt(playerBullet.damage);
            if (playerBullet != null)
            {
                entityVFX.PlayOnDamageVfx();
                ReduceHealth(enemy_Stat.GetDamageBullet(damage));
                Destroy(collision.gameObject);
            }
        }
    }
}
