using UnityEngine;
[System.Serializable]
public class Stat
{
    [SerializeField] private float baseValue;

    public float GetValue()
    {
        return baseValue;
    }

    public void SetBaseValue(float value)
    {
        baseValue = value;
    }

}
