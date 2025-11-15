using UnityEngine;

public class throwBomb_Player : PlayerState
{
    private Skill_BombThrow skillManager;
    private GameObject gunObject;
    private GameObject bombObject;
    
    public throwBomb_Player(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        // Tìm Skill_BombThrow component khi khởi tạo state
        skillManager = player.GetComponentInChildren<Skill_BombThrow>();
        
        if (skillManager == null)
        {
            Debug.LogError("Skill_BombThrow component not found! Make sure it's attached to Player or its children.");
        }
    }

    public override void Enter()
    {
        base.Enter();
        
        // Tìm Gun và Bomb objects
        Transform gunTransform = player.transform.Find("Gun");
        Transform bombTransform = player.transform.Find("Bomb");
        
        if (gunTransform != null)
        {
            gunObject = gunTransform.gameObject;
            gunObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Gun object not found as child of Player!");
        }
        
        if (bombTransform != null)
        {
            bombObject = bombTransform.gameObject;
            bombObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Bomb object not found as child of Player!");
        }

        // Bật trajectory dots (kiểm tra null trước)
        if (skillManager != null)
        {
            skillManager.EnableDots(true);
        }
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(0, 0);
        Vector2 dirToMouse = DirectionToMouse();
        player.HandleFlip(dirToMouse.x);
        skillManager.PredictTrajectory(dirToMouse);
        if (input.Player.Attack.WasPerformedThisFrame())
        {
            // throw bomb

            skillManager.EnableDots(false);
            skillManager.ConfirmTrajectory(dirToMouse);
            skillManager.ThrowBomb();

            stateMachine.ChangeState(player.idleState);
        }

        if (input.Player.ThrowBomb.WasCompletedThisFrame())
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        
        if (gunObject != null)
            gunObject.SetActive(true);
            
        if (bombObject != null)
            bombObject.SetActive(false);
        
        if (skillManager != null)
            skillManager.EnableDots(false);
        
        // Dừng di chuyển khi thoát state
        player.SetVelocity(0, 0);
    }

    public Vector2 DirectionToMouse()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouseWorldPos - player.transform.position).normalized;
        return direction;
    }
}
