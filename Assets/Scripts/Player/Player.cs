using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Player : Entity
{
    public static Player Instance { get; private set; }

    public InputSystem_Actions input;
    public idle_Player idleState { get; private set; }
    public move_Player moveState { get; private set; }
    public dash_Player dashState { get; private set; }

    public die_Player dieState { get; private set; }
    public throwBomb_Player throwBombState { get; private set; }
    
    [Header("Inputs")]
    public Vector2 moveInput;
    public float moveSpeed = 5f;

    public float lastDashTime = -Mathf.Infinity; // Thời điểm dash lần cuối
    public float dashCooldown = 0.3f; // Thời gian hồi dash (giây)

    [Header("VFX")]
    public ParticleSystem dust;
    public Entity_VFX dieVFX;

    [Header("Position Respawn")]
    public Transform respawnPoint;

    protected override void Awake()
    {
        base.Awake();

        input = new InputSystem_Actions();
        idleState = new idle_Player(this, stateMachine, "idle");
        moveState = new move_Player(this, stateMachine, "move");
        dashState = new dash_Player(this, stateMachine, "dash");
        throwBombState = new throwBomb_Player(this, stateMachine, "throwBomb");
        dieState = new die_Player(this, stateMachine, "die");
        dieVFX = GetComponent<Entity_VFX>();
    }
    
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Move.canceled += ctx => moveInput = Vector2.zero;
    }

    private void OnDisable()
    {
        input.Disable();
    }

    public override void EntityDeath()
    {
        base.EntityDeath();
        dieVFX.PlayDieVFX();
        GameManager.Instance.killEnemyScore++;
        Debug.Log("Player Died! Total Kills: " + GameManager.Instance.killEnemyScore);
        stateMachine.ChangeState(dieState);
    }
}
