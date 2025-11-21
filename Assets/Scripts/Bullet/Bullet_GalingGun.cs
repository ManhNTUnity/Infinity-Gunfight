using UnityEngine;

public class Bullet_GalingGun : Bullet
{
    public EntityData entityData;

    public override void Awake()
    {
        base.Awake();
        if (entityData != null)
        {
            damage = Mathf.RoundToInt(entityData.damageBullet); // Lấy sát thương từ EntityData
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Entity_Health enemyHealth = collision.GetComponent<Entity_Health>();
            if (enemyHealth != null)
            {
                enemyHealth.ReduceHealth(damage);
                ReturnObject(gameObject);
            }
        }
    }
}
