using UnityEngine;

[CreateAssetMenu(fileName = "NewEntityData", menuName = "Data/Entity")]
public class EntityData : ScriptableObject
{
    public float maxHp;
    public float maxAmor;
    public float damageBullet;
    public float damageBomb;
    public float cntBomb;
}
