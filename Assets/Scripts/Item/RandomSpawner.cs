using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public List<GameObject> spawnedItems = new List<GameObject>();
    
    [Header("Spawn Configuration")]
    [SerializeField] private int initialItemCount = 3; // Số item ban đầu
    [SerializeField] private int maxItemsOnMap = 10; // Số lượng item tối đa
    [SerializeField] private float spawnInterval = 3f; // Spawn mỗi 3 giây
    
    [Header("Runtime Info")]
    public List<GameObject> activeItems = new List<GameObject>(); // Danh sách items hiện có
    public GameObject itemContainer;

    private List<Transform> spawnPoints = new List<Transform>(); // Các vị trí spawn
    private float nextSpawnTime;

    private void Start()
    {
        // Load các vị trí spawn từ children của transform này
        LoadSpawnPoints();

        if (spawnPoints.Count == 0)
        {
            Debug.LogWarning("⚠️ No spawn points found! Add child GameObjects to define spawn locations.");
            return;
        }

        if (spawnedItems.Count == 0)
        {
            Debug.LogWarning("⚠️ No items in spawnedItems list! Add item prefabs to spawn.");
            return;
        }

        // Spawn số lượng item ban đầu
        for (int i = 0; i < initialItemCount; i++)
        {
            SpawnRandomItem();
        }

        // Thiết lập thời gian spawn tiếp theo
        nextSpawnTime = Time.time + spawnInterval;
    }

    private void Update()
    {
        // Dọn dẹp danh sách activeItems (loại bỏ items đã bị destroy)
        CleanUpActiveItems();

        // Kiểm tra xem có đủ điều kiện spawn không
        if (Time.time >= nextSpawnTime && activeItems.Count < maxItemsOnMap)
        {
            SpawnRandomItem();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void LoadSpawnPoints()
    {
        spawnPoints.Clear();

        // Lấy tất cả các transform con
        foreach (Transform child in transform)
        {
            spawnPoints.Add(child);
        }

        Debug.Log($"✅ Loaded {spawnPoints.Count} spawn points.");
    }

    private void SpawnRandomItem()
    {
        if (spawnPoints.Count == 0 || spawnedItems.Count == 0)
            return;

        // Chọn ngẫu nhiên vị trí spawn
        Transform randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

        // Chọn ngẫu nhiên item prefab
        GameObject randomItemPrefab = spawnedItems[Random.Range(0, spawnedItems.Count)];

        // Spawn item
        GameObject newItem = Instantiate(randomItemPrefab, randomSpawnPoint.position, Quaternion.identity);

        // Đặt parent nếu có container
        if (itemContainer != null)
        {
            newItem.transform.SetParent(itemContainer.transform);
        }

        // Thêm vào danh sách items đang active
        activeItems.Add(newItem);

        Debug.Log($"🎁 Spawned {randomItemPrefab.name} at {randomSpawnPoint.name}. Total items: {activeItems.Count}/{maxItemsOnMap}");
    }

    private void CleanUpActiveItems()
    {
        // Loại bỏ các items đã bị destroy (ví dụ khi Player nhặt)
        for (int i = activeItems.Count - 1; i >= 0; i--)
        {
            if (activeItems[i] == null)
            {
                activeItems.RemoveAt(i);
            }
        }
    }

    // Optional: Vẽ gizmos để hiển thị spawn points trong editor
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        foreach (Transform child in transform)
        {
            Gizmos.DrawWireSphere(child.position, 0.3f);
        }
    }
}