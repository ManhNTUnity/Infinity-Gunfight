using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UI_inGame : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private Entity_Health playerHealth;
    public Player player;

    [Header("UI Gun Display")]
    public GameObject gun_UI;
    public TextMeshProUGUI gun_Text;

    [Header("UI Bomb Display")]
    public GameObject bomb_UI;
    public TextMeshProUGUI bomb_Text;

    [Header("Player Weapon References")]
    private GameObject playerGun;
    private GameObject playerBomb;
    private SpawnBullet spawnBullet;

    [Header("Armor")]
    public List<Image> amorImages;

    private void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponent<Entity_Health>();

            Transform gunTransform = player.transform.Find("Gun");
            if (gunTransform != null)
            {
                playerGun = gunTransform.gameObject;
                spawnBullet = gunTransform.GetComponent<SpawnBullet>();
                if (spawnBullet == null)
                    spawnBullet = gunTransform.GetComponentInChildren<SpawnBullet>();
            }

            Transform bombTransform = player.transform.Find("Bomb");
            if (bombTransform != null)
                playerBomb = bombTransform.gameObject;
        }

        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = 100f;
        }
    }

    private void Update()
    {
        UpdateHealth();
        UpdateArmor();
        SyncWeaponUI();
        UpdateAmmoText();
        UpdateBombText();
    }

    private void UpdateHealth()
    {
        if (playerHealth == null || slider == null) return;
        slider.value = playerHealth.GetHealthPercent() * 100f;
    }

    private void UpdateArmor()
    {
        if (PlayerStat.instance == null || amorImages == null || amorImages.Count == 0)
            return;

        int armorSegments = Mathf.Clamp(Mathf.FloorToInt(PlayerStat.instance.maxAmor.GetValue() / 10f), 0, amorImages.Count);

        for (int i = amorImages.Count - 1; i >= 0 ; i--)
        {
            if (amorImages[i] != null)
                amorImages[i].enabled = i < armorSegments;
        }
    }

    private void SyncWeaponUI()
    {
        if (gun_UI != null && playerGun != null)
            gun_UI.SetActive(playerGun.activeSelf);

        if (bomb_UI != null && playerBomb != null)
            bomb_UI.SetActive(playerBomb.activeSelf);
    }

    private void UpdateAmmoText()
    {
        if (gun_Text == null) return;
        if (spawnBullet == null)
        {
            gun_Text.text = "--/--";
            return;
        }

        gun_Text.text = spawnBullet.IsReloading
            ? "RELOADING"
            : $"{spawnBullet.bulletsCnt}/∞";
    }

    private void UpdateBombText()
    {
        if (bomb_Text == null) return;
        if (PlayerStat.instance == null)
        {
            bomb_Text.text = "--";
            return;
        }

        bomb_Text.text = $"{PlayerStat.instance.CntBomb.GetValue()}/∞";
    }
}