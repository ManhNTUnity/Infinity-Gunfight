using UnityEngine;

public class Bullet_Player : Bullet
{
    public EntityData entityData;
    public Player player;

    private GunController gun;
    
    public override void Awake()
    {
        base.Awake();

        gun = FindAnyObjectByType<GunController>();
        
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
        if (collision.CompareTag("Enemy"))
        {
            Vector2 contactPoint = collision.ClosestPoint(transform.position);

            if (hitEffect != null)
                Instantiate(hitEffect, contactPoint, Quaternion.identity);

            ReturnObject(gameObject);
        }
    }

    public override void InitDirection()
    {
        if (gun != null)
        {
            Vector2 dir = gun.GetShootDirection();

            // spread
            float spread = (spawnBullet != null) ? spawnBullet.spreadAngle : 0f;
            if (spread != 0f)
            {
                float randomAngle = Random.Range(-spread, spread);
                dir = (Vector2)(Quaternion.AngleAxis(randomAngle, Vector3.forward) * dir);
            }

            directionBullet = dir.normalized;
            RotateBulletSprite();
        }
    }
}
