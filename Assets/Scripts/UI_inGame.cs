using UnityEngine;
using UnityEngine.UI;

public class UI_inGame : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private Entity_Health playerHealth;
    private Player player;
    
    [Header("UI Weapon Display")]
    public GameObject gun_UI;    // UI hi?n th? icon gun
    public GameObject bomb_UI;   // UI hi?n th? icon bomb
    
    [Header("Player Weapon References")]
    private GameObject playerGun;   // Gun th?c t? c?a Player
    private GameObject playerBomb;  // Bomb th?c t? c?a Player
    
    void Start()
    {
        // Tìm Player và l?y Entity_Health component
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
            
            // Tìm Gun và Bomb th?c t? t? Player
            Transform gunTransform = player.transform.Find("Gun");
            if (gunTransform != null)
            {
                playerGun = gunTransform.gameObject;
                Debug.Log("? Player Gun found!");
            }
            else
            {
                Debug.LogWarning("?? Gun object not found under Player!");
            }
            
            Transform bombTransform = player.transform.Find("Bomb");
            if (bombTransform != null)
            {
                playerBomb = bombTransform.gameObject;
                Debug.Log("? Player Bomb found!");
            }
            else
            {
                Debug.LogWarning("?? Bomb object not found under Player!");
            }
        }
        else
        {
            Debug.LogError("Player not found in scene!");
        }
        
        // Kh?i t?o slider
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = 100f;
        }
    }

    private void Update()
    {
        // C?p nh?t slider m?i frame theo HP c?a Player
        if (playerHealth != null && slider != null)
        {
            // L?y HP percent t? Entity_Health
            float healthPercent = playerHealth.GetHealthPercent();
            
            // C?p nh?t slider (0-1 ? 0-100)
            slider.value = healthPercent * 100f;
        }
        
        // ? ??NG B? UI V?I TR?NG THÁI WEAPON C?A PLAYER
        SyncWeaponUI();
    }
    
    private void SyncWeaponUI()
    {
        // N?u Player Gun ?ang active ? Gun UI c?ng active
        if (playerGun != null && gun_UI != null)
        {
            gun_UI.SetActive(playerGun.activeSelf);
        }
        
        // N?u Player Bomb ?ang active ? Bomb UI c?ng active
        if (playerBomb != null && bomb_UI != null)
        {
            bomb_UI.SetActive(playerBomb.activeSelf);
        }
    }
}
