using UnityEngine;

public class die_Player : PlayerState
{
    private GameObject gun;
    private GameObject bomb;
    private float deathTime;
    private float respawnDelay = 3f; // ✅ Thời gian chờ 3 giây
    private bool hasRespawned = false; // ✅ Flag để đảm bảo chỉ respawn 1 lần
    
    public die_Player(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        // ✅ RESET FLAG KHI VÀO STATE
        hasRespawned = false;
        
        // Play death VFX
        if (Player.Instance != null && Player.Instance.dieVFX != null)
        {
            Player.Instance.dieVFX.PlayDieVFX();
        }

        // Tìm Gun và Bomb
        gun = player.transform.Find("Gun")?.gameObject;
        bomb = player.transform.Find("Bomb")?.gameObject;
        
        // Ẩn Gun và Bomb
        if (gun != null) gun.SetActive(false);
        if (bomb != null) bomb.SetActive(false);
        
        // Vô hiệu hóa input và physics
        input.Disable();
        rb.simulated = false;
        player.SetVelocity(0, 0);

        // ✅ LƯU THỜI ĐIỂM CHẾT
        deathTime = Time.time;
        
        Debug.Log($"Player died at {deathTime:F2}s. Will respawn in {respawnDelay}s");
    }

    public override void Update()
    {
        base.Update();
        
        // ✅ KIỂM TRA NẾU ĐÃ QUA 3 GIÂY VÀ CHƯA RESPAWN
        if (!hasRespawned && Time.time >= deathTime + respawnDelay)
        {
            float timeSinceDeath = Time.time - deathTime;
            Debug.Log($"Respawn triggered! Time since death: {timeSinceDeath:F2}s");
            
            hasRespawned = true; // ✅ Đánh dấu đã respawn
            Respawn();
        }
    }

    public override void Exit()
    {
        base.Exit();
        // Reset flag khi thoát state
        hasRespawned = false;
    }

    private void Respawn()
    {
        Debug.Log("Player respawning...");
        
        // Phát âm thanh respawn
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(3);
        }
        
        // 1️⃣ TELEPORT VỀ VỊ TRÍ RESPAWN
        if (player.respawnPoint != null)
        {
            player.transform.position = player.respawnPoint.position;
            Debug.Log($"Player teleported to {player.respawnPoint.position}");
        }
        else
        {
            Debug.LogWarning("Respawn point is not set!");
        }
        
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
        
        Debug.Log("Player respawned successfully!");
    }
}
