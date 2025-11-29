using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour
{
    private Slider healthBar;
    private Entity entity;

    [SerializeField] protected float currentHealth;
    
    public float lastDamageTaken { get; private set; }
    public bool isDead { get; private set; }
    protected bool canTakeDamage = true;
    [Header("VFX")]
    public Entity_VFX entityVFX;


    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        healthBar = GetComponentInChildren<Slider>();
        SetupHealth();
    }

    private void Update()
    {
        UpdateHealthBar();
        ColorChanger();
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

    protected void ColorChanger()
    {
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


}
