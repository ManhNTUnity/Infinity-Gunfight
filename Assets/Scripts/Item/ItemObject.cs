using UnityEngine;

public class ItemObject : MonoBehaviour
{
    private SpriteRenderer sp;
    [SerializeField] private ItemData itemData;

    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        UpdateItem();
    }

    private void UpdateItem()
    {
        sp.sprite = itemData.itemIcon;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        AudioManager.instance.PlaySFX(1);
        if (collision.CompareTag("Player"))
        {
            if (itemData.itemName == "Defence_item")
            {
                PlayerStat.instance.maxAmor.SetBaseValue(PlayerStat.instance.maxAmor.GetValue() + 10f);
            }
            if(itemData.itemName == "Bomb_item")
            {
                PlayerStat.instance.CntBomb.SetBaseValue(PlayerStat.instance.CntBomb.GetValue() + 1f);
            }    
            if(itemData.itemName == "Health_item")
            {
                PlayerHealth.instance.BuffHealth();
            }
            Destroy(gameObject);
        }

    }
}
