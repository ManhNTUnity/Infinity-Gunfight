using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    public List<GameObject> spawnedItems = new List<GameObject>();
    private int radItem;
    public BoxCollider2D spawnArea; // Kéo vùng giới hạn vào đây (dùng BoxCollider2D làm biên)
    public LayerMask obstacleLayer; // Layer của tường/chướng ngại vật

    [Header("List Item Spawn")]
    public List<GameObject> activeItems = new List<GameObject>(); // Danh sách items hiện có
    public int maxItemsOnMap = 30; // Số lượng item tối đa trên bản đồ


    //void Start()
    //{
    //    SpawnItemSafe();
    //    radItem = Random.Range(0, 3); // Chọn ngẫu như từ 0 đến 2
    //}

    void Start()
    {
        // Spawn đủ 30 items khi bắt đầu gamewd
        for (int i = 0; i < maxItemsOnMap; i++)
        {
            radItem = Random.Range(0, 3);
            SpawnItemSafe();
        }

        // Kiểm tra và thay thế items mỗi 0.5 giây
        InvokeRepeating(nameof(CheckAndReplaceItems), 0.5f, 0.5f);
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
            // 0.5f là bán kính kiểm tra, tùy chỉnh theo kích thước vật phẩm
            if (!Physics2D.OverlapCircle(spawnPos, 0.5f, obstacleLayer))
            {
                validPosition = true;
            }
            attempts++;
        }

        if (validPosition)
        {
            GameObject newItem = Instantiate(spawnedItems[radItem], spawnPos, Quaternion.identity);
            activeItems.Add(newItem); // ← Thêm vào danh sách tracking
        }
        else
        {
            Debug.LogWarning("Không tìm được vị trí trống để spawn!");
        }
    }

    Vector2 GetRandomPosition()
    {
        Bounds bounds = spawnArea.bounds;
        float x = Random.Range(bounds.min.x, bounds.max.x); // Lấy vị trí x ngẫu nhiên trong vùng
        float y = Random.Range(bounds.min.y, bounds.max.y); // Lấy vị trí y ngẫu nhiên trong vùng
        return new Vector2(x, y);
    }


    void CheckAndReplaceItems()
    {
        // Xóa các items đã bị destroy khỏi danh sách
        activeItems.RemoveAll(item => item == null);

        // Nếu thiếu items, spawn thêm để đủ 30
        int missingCount = maxItemsOnMap - activeItems.Count;
        for (int i = 0; i < missingCount; i++)
        {
            SpawnItemSafe();
        }
    }
}