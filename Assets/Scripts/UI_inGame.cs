using UnityEngine;
using UnityEngine.UI;

public class UI_inGame : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private Entity_Health playerHealth;

    void Start()
    {
        // Tìm Player và l?y Entity_Health component
        Player player = FindAnyObjectByType<Player>();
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
    }
}
