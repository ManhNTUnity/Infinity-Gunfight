using UnityEngine;

public class Bullet_Player : Bullet
{
    public EntityData entityData;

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
}
