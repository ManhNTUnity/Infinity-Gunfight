using UnityEngine;

public class PlayerHealth : Entity_Health
{
    static public PlayerHealth instance;
    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1;
    protected override void Awake()
    {
        base.Awake();
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void BuffHealth()
    {
        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);  
    }

    public void RegenerateHealth()
    {
        float regenAmount = 20f;
        IncreaseHealth(regenAmount);
    }

    public void IncreaseHealth(float healAmount)
    {
        if (isDead)
            return;

        float newHealth = currentHealth + healAmount;
        float maxHealth = 100f;

        currentHealth = Mathf.Min(newHealth, maxHealth);
        UpdateHealthBar();
    }
}
