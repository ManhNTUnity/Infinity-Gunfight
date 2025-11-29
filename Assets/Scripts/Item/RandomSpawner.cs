using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public List<GameObject> spawnedItems = new List<GameObject>();
    public BoxCollider2D spawnArea; // Kéo vùng giới hạn vào đây (dùng BoxCollider2D làm biên)
    public LayerMask obstacleLayer; // Layer của tường/chướng ngại vật
    
    [Header("Spawn Configuration")]
    [SerializeField] private int initialItemCount = 3; // Số item ban đầu
    [SerializeField] private int maxItemsOnMap = 10; // Số lượng item tối đa
    [SerializeField] private float spawnInterval = 3f; // Spawn mỗi 3 giây
    
    [Header("Runtime Info")]
    public List<GameObject> activeItems = new List<GameObject>(); // Danh sách items hiện có
    public GameObject itemContainer;

    void Start()
    {
        // ✅ SPAWN 3 ITEMS BAN ĐẦU
        for (int i = 0; i < initialItemCount; i++)
        {
            SpawnItemSafe();
        }
        
        // ✅ MỖI 3 GIÂY SPAWN THÊM 1 ITEM
        InvokeRepeating(nameof(SpawnNewItem), spawnInterval, spawnInterval);
        
        // Kiểm tra và dọn dẹp items bị destroy mỗi 0.5 giây
        InvokeRepeating(nameof(CleanupDestroyedItems), 0.5f, 0.5f);
    }

    void SpawnNewItem()
    {
        // ✅ KIỂM TRA CHƯA ĐẠT TỐI ĐA THÌ MỚI SPAWN
        if (activeItems.Count < maxItemsOnMap)
        {
            SpawnItemSafe();
        }
        else
        {
            Debug.Log($"⚠️ Max items reached ({maxItemsOnMap}). Waiting for items to be collected...");
        }
    }

    void SpawnItemSafe()
    {
        Vector2 spawnPos = Vector2.zero; // vị trí spawn tạm thời
        bool validPosition = false; // cờ kiểm tra vị trí hợp lệ
        int attempts = 0; // biến đếm số lần thử

        // Thử tìm vị trí hợp lệ tối đa 30 lần để tránh treo game
        while (!validPosition && attempts < 30)
        {
            spawnPos = GetRandomPosition();
            // Kiểm tra xem tại vị trí đó có va chạm với Tường (Obstacle) không
            // 2f là bán kính kiểm tra, tùy chỉnh theo kích thước vật phẩm
            if (!Physics2D.OverlapCircle(spawnPos, 3f, obstacleLayer)) 
            {
                validPosition = true;
            }
            attempts++;
        }

        if (validPosition)
        {
            // Chọn ngẫu nhiên item từ list
            int randomIndex = Random.Range(0, spawnedItems.Count);
            GameObject newItem = Instantiate(spawnedItems[randomIndex], spawnPos, Quaternion.identity);
            
            // Đặt parent vào container
            if (itemContainer != null)
            {
                newItem.transform.SetParent(itemContainer.transform);
            }
            
            // Thêm vào danh sách tracking
            activeItems.Add(newItem);
        }
        else
        {
            Debug.LogWarning("⚠️ Không tìm được vị trí trống để spawn sau 30 lần thử!");
        }
    }

    Vector2 GetRandomPosition()
    {
        Bounds bounds = spawnArea.bounds;
        float x = Random.Range(bounds.min.x, bounds.max.x); // Lấy vị trí x ngẫu nhiên trong vùng
        float y = Random.Range(bounds.min.y, bounds.max.y); // Lấy vị trí y ngẫu nhiên trong vùng
        return new Vector2(x, y);
    }

    void CleanupDestroyedItems()
    {
        // Xóa các items đã bị destroy khỏi danh sách
        int beforeCount = activeItems.Count;
        activeItems.RemoveAll(item => item == null);
        
        if (beforeCount != activeItems.Count)
        {
            Debug.Log($"🗑️ Cleaned up {beforeCount - activeItems.Count} destroyed items. Current: {activeItems.Count}/{maxItemsOnMap}");
        }
    }
    
    private void OnDestroy()
    {
        // Hủy tất cả InvokeRepeating khi object bị destroy
        CancelInvoke(nameof(SpawnNewItem));
        CancelInvoke(nameof(CleanupDestroyedItems));
    }
}