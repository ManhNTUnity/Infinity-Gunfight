using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu dùng TextMeshPro

public class UI_inGame : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private Entity_Health playerHealth;
    private Player player;
    
    [Header("UI Weapon Display")]
    public GameObject gun_UI;    // UI hiển thị icon gun
    public GameObject bomb_UI;   // UI hiển thị icon bomb
    public TextMeshProUGUI gun_Text; // Text hiển thị số đạn (hoặc dùng Text nếu không dùng TMP)
    
    [Header("Player Weapon References")]
    private GameObject playerGun;   // Gun thực tế của Player
    private GameObject playerBomb;  // Bomb thực tế của Player
    private SpawnBullet spawnBullet; // Component quản lý đạn
    
    void Start()
    {
        // Tìm Player và lấy Entity_Health component
        player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            playerHealth = player.GetComponent<Entity_Health>();
            
            if (playerHealth == null)
            {
                Debug.LogError("Entity_Health component not found on Player!");
            }
            else
            {
                Debug.Log("Player health found! Tracking HP...");
            }
            
            // Tìm Gun và Bomb thực tế từ Player
            Transform gunTransform = player.transform.Find("Gun");
            if (gunTransform != null)
            {
                playerGun = gunTransform.gameObject;
                
                // Tìm SpawnBullet component trong Gun
                spawnBullet = gunTransform.GetComponent<SpawnBullet>();
                if (spawnBullet == null)
                {
                    // Thử tìm trong children
                    spawnBullet = gunTransform.GetComponentInChildren<SpawnBullet>();
                }
                
                if (spawnBullet != null)
                {
                    Debug.Log("✅ SpawnBullet found! Ammo tracking enabled.");
                }
                else
                {
                    Debug.LogWarning("⚠️ SpawnBullet component not found!");
                }
                
                Debug.Log("✅ Player Gun found!");
            }
            else
            {
                Debug.LogWarning("⚠️ Gun object not found under Player!");
            }
            
            Transform bombTransform = player.transform.Find("Bomb");
            if (bombTransform != null)
            {
                playerBomb = bombTransform.gameObject;
                Debug.Log("✅ Player Bomb found!");
            }
            else
            {
                Debug.LogWarning("⚠️ Bomb object not found under Player!");
            }
        }
        else
        {
            Debug.LogError("Player not found in scene!");
        }
        
        // Khởi tạo slider
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = 100f;
        }
    }

    private void Update()
    {
        // Cập nhật slider mỗi frame theo HP của Player
        if (playerHealth != null && slider != null)
        {
            // Lấy HP percent từ Entity_Health
            float healthPercent = playerHealth.GetHealthPercent();
            
            // Cập nhật slider (0-1 → 0-100)
            slider.value = healthPercent * 100f;
        }
        
        // ✅ ĐỒNG BỘ UI VỚI TRẠNG THÁI WEAPON CỦA PLAYER
        SyncWeaponUI();
        
        // ✅ CẬP NHẬT SỐ ĐẠN
        UpdateAmmoText();
    }
    
    private void SyncWeaponUI()
    {
        // Nếu Player Gun đang active → Gun UI cũng active
        if (playerGun != null && gun_UI != null)
        {
            gun_UI.SetActive(playerGun.activeSelf);
        }
        
        // Nếu Player Bomb đang active → Bomb UI cũng active
        if (playerBomb != null && bomb_UI != null)
        {
            bomb_UI.SetActive(playerBomb.activeSelf);
        }
    }
    
    private void UpdateAmmoText()
    {
        // Chỉ cập nhật khi có SpawnBullet và gun_Text
        if (spawnBullet != null && gun_Text != null)
        {
            // Hiển thị: "7/7" hoặc "3/7" hoặc "RELOADING..."
            if (spawnBullet.IsReloading)
            {
                gun_Text.text = "RELOADING";
            }
            else
            {
                gun_Text.text = $"{spawnBullet.bulletsCnt}/∞";
            }
        }
    }
}
