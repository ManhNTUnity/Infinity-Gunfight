using System;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public event Action OnFlipped;

    [Header("Entity Data")]
    [SerializeField] protected EntityData entityData; // ? Thêm EntityData

    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }

    protected StateMachine stateMachine;

    public bool facingRight = true;
    public int facingDir { get; private set; } = 1;

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stateMachine = new StateMachine();
    }

    protected virtual void Start()
    {
        // Có th? load data t? EntityData ? ?ây
        if (entityData != null)
        {
            // Ví d?: kh?i t?o HP, Armor t? EntityData
            Debug.Log($"Entity loaded with MaxHP: {entityData.maxHp}, MaxArmor: {entityData.maxAmor}");
        }
        else
        {
            Debug.LogWarning("EntityData is not assigned!");
        }
    }

    protected virtual void Update()
    {
        stateMachine.UpdateActiveState();
    }


    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }

    public void HandleFlip(float xVelcoity)
    {
        if (xVelcoity > 0 && facingRight == false)
            Flip();
        else if (xVelcoity < 0 && facingRight)
            Flip();
    }

    public void Flip()
    {
        //Debug.Log(rb.linearVelocity.x);
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDir = facingDir * -1;

        OnFlipped?.Invoke();
    }

    public virtual void EntityDeath()
    {
    }
}
