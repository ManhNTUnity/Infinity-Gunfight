using UnityEngine;

public class EnemyHealth : Entity_Health
{
    private Entity_Stat entity_Stat;
    protected override void Awake()
    {
        base.Awake();
        entity_Stat = GetComponent<Entity_Stat>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Bullet_Player playerBullet = collision.GetComponent<Bullet_Player>();
            int damage = Mathf.RoundToInt(playerBullet.damage);
            if (playerBullet != null)
            {
                ReduceHealth(entity_Stat.GetDamageBullet(damage));
                Destroy(collision.gameObject);
            }
        }
    }
}
