using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Player : Entity
{
    public InputSystem_Actions input;

    public idle_Player idleState { get; private set; }
    public move_Player moveState { get; private set; }
    [Header("Inputs")]

    public Vector2 moveInput;
    public float moveSpeed = 5f;


    protected override void Awake()
    {
        base.Awake();

        input = new InputSystem_Actions();
        idleState = new idle_Player(this, stateMachine, "idle");
        moveState = new move_Player(this, stateMachine, "move");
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


}
