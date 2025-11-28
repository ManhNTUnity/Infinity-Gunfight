using UnityEngine;

public class Enemy_Stat : Entity_Stat
{
    [ContextMenu("Update Default Player Stats")]

    public override void UpdateDefaultStats()
    {
        if (entityData != null)
        {
            maxHp.SetBaseValue(entityData.maxHp);
            maxAmor.SetBaseValue(entityData.maxAmor);
            damageBullet.SetBaseValue(entityData.damageBullet);
            damageBomb.SetBaseValue(entityData.damageBomb);
        }
        else
        {
            Debug.LogWarning("EntityData is not assigned!");
        }
    }
}
