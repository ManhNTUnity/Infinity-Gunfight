using UnityEngine;

public class PlayerHealth : Entity_Health
{
    static public PlayerHealth instance;
    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1; // thời gian giữa các lần hồi máu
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
        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);  // Bắt đầu hồi máu định kỳ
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

        currentHealth = Mathf.Min(newHealth, maxHealth); // Đảm bảo không vượt quá máu tối đa
        UpdateHealthBar();
        if(currentHealth == maxHealth)
            CancelInvoke("RegenerateHealth");
    }
}
