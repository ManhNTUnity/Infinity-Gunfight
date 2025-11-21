using UnityEngine;

public class Entity_Stat : MonoBehaviour
{
    public EntityData entityData;
    [Header("Stats")]
    public Stat maxHp;
    public Stat maxAmor;
    public Stat damageBullet;
    public Stat damageBomb;
    public float GetMaxAmor()
    {
        float baseAmor = maxAmor.GetValue();
        float bonusAmor = 10f;
        return baseAmor + bonusAmor;
    }

    public float GetMaxMitigation()
    {
        float maxAmorValue = GetMaxAmor();
        float mitigation = maxAmorValue / (maxAmorValue + 100f);
        return Mathf.Clamp(mitigation, 0f, 0.5f); // trả về tối đa 50% giảm sát thương
    }

    public float GetMaxHp()
    {
        return maxHp.GetValue();
    }

    public float GetDamageBullet()
    {
        float baseDamage = damageBullet.GetValue();
        float finalDamage = baseDamage * (1 - GetMaxMitigation());
        return finalDamage;
    }

    public float GetDamageBomb()
    {
        float baseDamage = damageBomb.GetValue();
        float finalDamage = baseDamage * (1 - GetMaxMitigation());
        return finalDamage;
    }

    [ContextMenu("Update Default Stats")]

    public void UpdateDefaultStats()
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
