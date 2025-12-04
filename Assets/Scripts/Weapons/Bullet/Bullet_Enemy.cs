using UnityEngine;

public class Bullet_Enemy : Bullet
{
    public EntityData entityData;
    [SerializeField] private bool isPlayerTeam;
    
    public override void Awake()
    {
        base.Awake();

        if (entityData != null)
        {
            damage = Mathf.RoundToInt(entityData.damageBullet); // ✅ Ép kiểu float → int
        }
        else
        {
            Debug.LogWarning("Bullet_Player: EntityData is not assigned!");
        }
    }
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);

        if (!isPlayerTeam)
        {
            if (collision.CompareTag("Player"))
            {
                Vector2 contactPoint = collision.ClosestPoint(transform.position);

                if (hitEffect != null)
                    Instantiate(hitEffect, contactPoint, Quaternion.identity);

                ReturnObject(gameObject);
            }
        }
        else
        {
            if (collision.CompareTag("Enemy"))
            {
                Vector2 contactPoint = collision.ClosestPoint(transform.position);

                if (hitEffect != null)
                    Instantiate(hitEffect, contactPoint, Quaternion.identity);

                ReturnObject(gameObject);
            }
        }
        
    }
}
