using UnityEngine;

public class Entity_Stat : MonoBehaviour
{
    public EntityData entityData;
    [Header("Stats")]
    public Stat maxHp;
    public Stat maxAmor;
    public Stat damageBullet;
    public Stat damageBomb;

    // Update Stats
    public float UpdateAmor()
    {
        float baseAmor = maxAmor.GetValue();
        float bonusAmor = 10f;
        return baseAmor + bonusAmor;
    }

    // Get Stats

    public float GetMaxMitigation()
    {
        float maxAmorValue = UpdateAmor();
        float mitigation = maxAmorValue / (maxAmorValue + 100f);
        return Mathf.Clamp(mitigation, 0f, 0.5f); // trả về tối đa 50% giảm sát thương
    }

    public float GetMaxHp()
    {
        return maxHp.GetValue();
    }

    public float GetDamageBullet(float damageBullet)
    {
        float baseDamage = damageBullet;
        float finalDamage = baseDamage * (1 - GetMaxMitigation());
        return finalDamage;
    }

    public float GetDamageBomb()
    {
        float baseDamage = damageBomb.GetValue();
        float finalDamage = baseDamage * (1 - GetMaxMitigation());
        return finalDamage;
    }

    public virtual void UpdateDefaultStats()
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
