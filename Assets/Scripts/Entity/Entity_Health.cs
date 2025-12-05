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
        // ? KI?M TRA N?U ?� CH?T HO?C KH�NG TH? NH?N DAMAGE
        if (isDead || !canTakeDamage)
        {
            Debug.LogWarning($"{gameObject.name}: Cannot take damage (isDead: {isDead}, canTakeDamage: {canTakeDamage})");
            return;
        }
        
        if (entityVFX != null)
        {
            entityVFX.PlayOnDamageVfx();
        }
        
        currentHealth = currentHealth - damage;
        UpdateHealthBar();

        Debug.Log($"{gameObject.name}: Took {damage} damage. Current HP: {currentHealth}/{100}");

        // ? CH? G?I DIE N?U CH?A CH?T V� M�U <= 0
        if (currentHealth <= 0 && !isDead)
        {
            Debug.Log($"{gameObject.name}: Health <= 0, calling Die()");
            Die();
        }
    }

    protected virtual void Die()
    {
        // ? KI?M TRA N?U ?� CH?T TH� RETURN
        if (isDead)
        {
            Debug.LogWarning($"{gameObject.name}: Die() called but already dead!");
            return;
        }
        
        isDead = true;
        Debug.Log($"{gameObject.name}: Die() - isDead set to true");
        entity?.EntityDeath();
    }

    // ? PUBLIC METHOD ?? RESET DEATH STATE KHI RESPAWN
    public void ResetDeathState()
    {
        isDead = false;
        canTakeDamage = true;
        Debug.Log($"{gameObject.name}: Death state reset - isDead = false, canTakeDamage = true");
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
