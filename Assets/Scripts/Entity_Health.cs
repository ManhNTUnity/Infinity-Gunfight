using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour
{
    private Slider healthBar;
    private Entity entity;
    public Player player;

    [SerializeField] protected float currentHealth;
    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1;
    [SerializeField] private bool canRegenerateHealth = true;
    public float lastDamageTaken { get; private set; }
    public bool isDead { get; private set; }
    protected bool canTakeDamage = true;

    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        healthBar = GetComponentInChildren<Slider>();
        player = GetComponent<Player>();
        SetupHealth();
    }

    private void SetupHealth()
    {
        currentHealth = 100f;
        UpdateHealthBar();
        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    private void Update()
    {
        UpdateHealthBar();
        //if(currentHealth > 0)
        //ReduceHealth(1f);
    }

    //public virtual bool TakeDamage(float damage,float elementalDamage,ElementType element,Transform damageDealer)
    //{
    //    if (isDead || canTakeDamage == false)
    //        return false;


    //    Entity_Stats attackerStats = damageDealer.GetComponent<Entity_Stats>();
    //    float armorReduction = attackerStats != null ? attackerStats.GetArmorReduction() : 0;
    //    //float mitigation = entityStats != null ? entityStats.GetArmorMitigation(armorReduction) : 0;
    //    //float resistance = entityStats != null ? entityStats.GetElementalResistance(element) : 0;

    //    //float physicalDamageTaken = damage * (1 - mitigation);
    //    //float elementalDamageTaken = elementalDamage * (1 - resistance);

    //    TakeKnockback(damageDealer, physicalDamageTaken);
    //    ReduceHealth(physicalDamageTaken + elementalDamageTaken);

    //    lastDamageTaken = physicalDamageTaken + elementalDamageTaken;

    //    return true;
    //}

    public void SetCanTakeDamage(bool canTakeDamage) => this.canTakeDamage = canTakeDamage;

    
    private void RegenerateHealth()
    {
        if (canRegenerateHealth == false)
            return;

        float regenAmount = 5f;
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

    public void ReduceHealth(float damage)
    {
        currentHealth = currentHealth - damage;
        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        isDead = true;
        player?.EntityDeath();
    }

    public float GetHealthPercent() => currentHealth / 100f;

    public void SetHealthToPercent(float percent)
    {
        currentHealth = 100f * Mathf.Clamp01(percent);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.value = currentHealth / 100f;
    }


}
