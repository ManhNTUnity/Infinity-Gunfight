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
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Picked up " + itemData.itemName);
            Destroy(gameObject);
        }

    }
}
