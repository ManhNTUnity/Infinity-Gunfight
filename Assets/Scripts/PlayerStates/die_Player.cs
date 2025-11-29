using UnityEngine;

public class die_Player : PlayerState
{
    private GameObject gun;
    private GameObject bomb;
    private float deathTime;
    private float respawnDelay = 3f; // Thời gian chờ 3 giây
    
    public die_Player(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        // Tìm Gun và Bomb
        gun = player.transform.Find("Gun").gameObject;
        bomb = player.transform.Find("Bomb").gameObject;
        
        // Ẩn Gun và Bomb
        gun.SetActive(false);
        bomb.SetActive(false);
        
        // Vô hiệu hóa input và physics
        input.Disable();
        rb.simulated = false;
        player.SetVelocity(0, 0);
        
        // Lưu thời điểm chết
        deathTime = Time.time;
        
        Debug.Log("Player died! Will respawn in 3 seconds...");
    }

    public override void Update()
    {
        base.Update();
        // Kiểm tra đã qua 3 giây chưa
        if (Time.time >= deathTime + respawnDelay)
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        Debug.Log("Player respawning...");
        AudioManager.instance.PlaySFX(3); // Phát âm thanh respawn
        // 1️⃣ TELEPORT VỀ VỊ TRÍ (0, 0)
        player.transform.position = new Vector3(0, 0, player.transform.position.z);
        Debug.Log("Player teleported to (0, 0)");
        
        // 2️⃣ HỒI LẠI 100 MÁU
        Entity_Health health = player.GetComponent<Entity_Health>();
        if (health != null) 
        {
            health.SetHealthToPercent(1f); // 100% máu
            
            // Reset isDead flag
            typeof(Entity_Health)
                .GetField("isDead", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(health, false);
            
            Debug.Log("Player health restored to 100!");
        }
        
        // 3️⃣ BẬT LẠI INPUT VÀ PHYSICS
        input.Enable();
        rb.simulated = true;
        
        // 4️⃣ RESET VELOCITY
        rb.linearVelocity = Vector2.zero;
        
        // 5️⃣ BẬT LẠI GUN
        if (gun != null)
            gun.SetActive(true);
        
        // 6️⃣ ĐẢM BẢO BOMB TẮT
        if (bomb != null)
            bomb.SetActive(false);
        
        // 7️⃣ CHUYỂN VỀ IDLE STATE
        stateMachine.ChangeState(player.idleState);
        
        Debug.Log("Player respawned at (0, 0)! Back to idle state.");
    }
}
