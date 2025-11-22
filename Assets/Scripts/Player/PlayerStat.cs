using UnityEngine;

public class PlayerStat : Entity_Stat
{
    static public PlayerStat instance;
    public Stat CntBomb;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public float GetCntBomb()
    {
        return CntBomb.GetValue();
    }

    [ContextMenu("Update Default Player Stats")]

    public override void UpdateDefaultStats()
    {
        if (entityData != null)
        {
            maxHp.SetBaseValue(entityData.maxHp);
            maxAmor.SetBaseValue(entityData.maxAmor);
            damageBullet.SetBaseValue(entityData.damageBullet);
            damageBomb.SetBaseValue(entityData.damageBomb);
            CntBomb.SetBaseValue(entityData.cntBomb);
        }
        else
        {
            Debug.LogWarning("EntityData is not assigned!");
        }
    }

}
