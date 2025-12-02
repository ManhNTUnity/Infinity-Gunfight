using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : Entity_Health
{
    static public PlayerHealth instance;

    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1; // thời gian giữa các lần hồi máu
    // số lần hồi máu
    public int regenTickMax = 5;
    public int currentRegenTicks = 0;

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

    protected override void Update()
    {
        base.Update();
        ColorChanger();
    }

    public void BuffHealth()
    {
        CancelInvoke(nameof(RegenerateHealth));
        currentRegenTicks = 0;
        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);  // Bắt đầu hồi máu định kỳ
    }

    public void RegenerateHealth()
    {
        if (isDead || currentHealth >= 100f || currentRegenTicks >= regenTickMax) // Kiểm tra trước khi hồi máu
        {
            CancelInvoke(nameof(RegenerateHealth));
            return;
        }
        currentRegenTicks++;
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
        if(currentHealth >= maxHealth)
        {
            currentRegenTicks = 0;
            CancelInvoke("RegenerateHealth");
        }
    }

    public void ColorChanger()
    {
        Slider healthBar = GetComponentInChildren<Slider>();
        if (healthBar == null)
            return;

        Image fill = healthBar.fillRect.GetComponent<Image>();

        if (fill != null)
        {
            if (currentHealth > 70)
            {
                fill.color = Color.green;
            }
            else if (currentHealth > 30)
            {
                fill.color = Color.yellow;
            }
            else
            {
                fill.color = Color.red;
            }
        }
    }

    // lOGIC nhận sát thương từ đạn địch
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            Bullet_Enemy enemyBullet = collision.GetComponent<Bullet_Enemy>();
            int damage = Mathf.RoundToInt(enemyBullet.damage);
            if (enemyBullet != null)
            {
                ReduceHealth(PlayerStat.instance.GetDamageBullet(damage));
                Destroy(collision.gameObject);
            }
        }
    }
    
}
