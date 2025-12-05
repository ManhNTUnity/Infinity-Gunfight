using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UI_inGame : MonoBehaviour
{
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

    [Header("UI KDA")]
    public Slider kdaEnemybar;
    public TextMeshProUGUI textKdaEnemy;
    
    [Header("UI KDA")]
    public Slider kdaPlayerbar;
    public TextMeshProUGUI textKdaPlayer;

    private void Start()
    {
        if (player != null)
        {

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

    }

    private void Update()
    {
        UpdateArmor();
        SyncWeaponUI();
        UpdateAmmoText();
        UpdateBombText();
        UpdateTextBarKDAEnemy();
        UpdateTextBarKDAPlayer();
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

    private void UpdateTextBarKDAEnemy()
    {
        kdaEnemybar.value = (float)GameManager.Instance.killEnemyScore / 20f;
        textKdaEnemy.text = GameManager.Instance.killEnemyScore.ToString() + "/20";
    }

    private void UpdateTextBarKDAPlayer()
    {
        kdaPlayerbar.value = (float)GameManager.Instance.killPlayerScore / 20f;
        textKdaPlayer.text = GameManager.Instance.killPlayerScore.ToString() + "/20";
    }
    
}