using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour
{
    public Slider healthBar;
    private Entity entity;

    [SerializeField] public float currentHealth;
    
    public float lastDamageTaken { get; private set; }
    public bool isDead { get; private set; }
    protected bool canTakeDamage = true;
    [Header("VFX")]
    public Entity_VFX entityVFX;


    protected virtual void Awake()
    {
        entityVFX = GetComponent<Entity_VFX>();
        entity = GetComponent<Entity>();
        healthBar = GetComponentInChildren<Slider>();
        SetupHealth();
    }

    protected virtual void Update()
    {
        UpdateHealthBar();
        
    }

    protected virtual void SetupHealth()
    {
        currentHealth = 100f;
        UpdateHealthBar();
    }

    public void SetCanTakeDamage(bool canTakeDamage) => this.canTakeDamage = canTakeDamage;

    public void ReduceHealth(float damage)
    {
        entityVFX.PlayOnDamageVfx();
        currentHealth = currentHealth - damage;
        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        isDead = true;
        entity?.EntityDeath();
    }

    public float GetHealthPercent() => currentHealth / 100f;

    public void SetHealthToPercent(float percent)
    {
        currentHealth = 100f * Mathf.Clamp01(percent);
        UpdateHealthBar();
    }

    protected void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.value = currentHealth / 100f;
    }

}
