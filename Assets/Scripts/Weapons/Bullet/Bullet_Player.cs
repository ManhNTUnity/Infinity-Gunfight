using UnityEngine;

public class Bullet_Player : Bullet
{
    public EntityData entityData;
    public Player player;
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
        Vector3 spawnPos = spawnBullet.positionSpawn.position;
        Vector2 from = new Vector2(spawnPos.x, spawnPos.y);
        Vector2 to;

        if (rotationEntity != null && rotationEntity.nearestEnemy != null)
        {
            Transform nearestEnemy = rotationEntity.nearestEnemy;
            to = new Vector2(nearestEnemy.position.x, nearestEnemy.position.y);
        }
        else if (player != null)
        {
            if (player.facingDir == 1)
                to = from + Vector2.right;
            else if (player.facingDir == -1)
                to = from + Vector2.left;
            else
            {
                Vector3 gunForward = spawnBullet.positionSpawn.right;
                to = from + new Vector2(gunForward.x, gunForward.y);
            }
        }
        else
        {
            Vector3 gunForward = spawnBullet.positionSpawn.right;
            to = from + new Vector2(gunForward.x, gunForward.y);
        }

        // Hướng cơ bản
        Vector2 baseDir = (to - from).normalized;

        // Thêm độ lệch ngẫu nhiên theo góc (spread)
        float spreadAngle = spawnBullet != null ? spawnBullet.spreadAngle : 0f;
        if (spreadAngle != 0f)
        {
            float randomAngle = Random.Range(-spreadAngle, spreadAngle);
            // Xoay vector hướng theo góc ngẫu nhiên trên trục Z
            baseDir = (Vector2)(Quaternion.AngleAxis(randomAngle, Vector3.forward) * baseDir);
        }

        directionBullet = baseDir.normalized;

        // ✅ XOAY SPRITE CỦA ĐẠN THEO HƯỚNG BAY
        RotateBulletSprite();
    }

}
