using UnityEngine;

public class Skill_BombThrow : MonoBehaviour
{
    private Transform[] dots;
    [SerializeField] private int numberOfDots = 20;
    [SerializeField] private GameObject predictionDot;
    [SerializeField] private float spaceBetweenDots = .05f;
    public float swordGravity = 1f;
    public float currentThrowPower = 10f;

    [Header("Bomb Settings")]
    [SerializeField] private GameObject bombPrefab; // Prefab của bomb (PHẢI GÁN TRONG INSPECTOR)
    [SerializeField] private float bombCooldown = 2f;
    
    private Vector2 confirmedDirection;
    private float lastBombTime = -Mathf.Infinity;

    public void Awake()
    {
        dots = GenerateDots();
    }

    private Transform[] GenerateDots()
    {
        Transform[] newDots = new Transform[numberOfDots];

        for (int i = 0; i < numberOfDots; i++)
        {
            newDots[i] = Instantiate(predictionDot, transform.position, Quaternion.identity, transform).transform;
            newDots[i].gameObject.SetActive(false);
        }

        return newDots;
    }

    public void EnableDots(bool enable) // Bật/tắt hiệu ứng đường dẫn
    {
        if (dots == null) return;
        
        foreach (Transform t in dots)
        {
            if (t != null)
                t.gameObject.SetActive(enable);
        }
    }

    public void PredictTrajectory(Vector2 direction)
    {
        if (dots == null) return;
        
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].position = GetTrajectoryPoint(direction, i * spaceBetweenDots);
        }
    }

    private Vector2 GetTrajectoryPoint(Vector2 direction, float t)
    {
        float scaledThrowPower = currentThrowPower * 10;

        // Vận tốc ban đầu - tốc độ và hướng ném
        Vector2 initialVelocity = direction * scaledThrowPower;

        // Trọng lực kéo bomb xuống theo thời gian
        Vector2 gravityEffect = 0.5f * Physics2D.gravity * swordGravity * (t * t);

        // Tính toán vị trí dự đoán sau thời gian 't'
        Vector2 predictedPoint = (initialVelocity * t) + gravityEffect;

        Vector2 playerPosition = transform.root.position;

        return playerPosition + predictedPoint;
    }

    // THROW BOMB
    public void ConfirmTrajectory(Vector2 direction)
    {
        confirmedDirection = direction;
        Debug.Log("Trajectory confirmed with direction: " + direction);
    }

    public void ThrowBomb()
    {
        // Kiểm tra cooldown
        if (Time.time < lastBombTime + bombCooldown)
        {
            Debug.LogWarning("Bomb on cooldown! Wait: " + (lastBombTime + bombCooldown - Time.time).ToString("F1") + "s");
            return;
        }

        // Kiểm tra prefab
        if (bombPrefab == null)
        {
            Debug.LogError("❌ Bomb prefab is NOT assigned! Please assign it in Inspector!");
            return;
        }

        // Kiểm tra dots
        if (dots == null || dots.Length < 2)
        {
            Debug.LogError("Prediction dots not initialized!");
            return;
        }

        // Tạo bomb tại vị trí dots[1] (gần player)
        Vector3 spawnPosition = dots[1].position;
        GameObject newBomb = Instantiate(bombPrefab, spawnPosition, Quaternion.identity);
        
        // ✅ ĐẢM BẢO BOMB ĐƯỢC ACTIVE
        newBomb.SetActive(true);
        
        Debug.Log($"✅ Bomb spawned at: {spawnPosition}, Active: {newBomb.activeSelf}");

        // Lấy vị trí đích (dots cuối cùng) - bomb sẽ destroy khi đến đây
        Vector2 targetPosition = dots[dots.Length - 1].position;

        // Setup bomb với velocity và target
        BombObject bombScript = newBomb.GetComponent<BombObject>();
        if (bombScript != null)
        {
            Vector2 throwVelocity = GetThrowVelocity();
            bombScript.Setup(throwVelocity, swordGravity, targetPosition);
            
            Debug.Log($"🎯 Bomb thrown! Velocity: {throwVelocity}, Target: {targetPosition}, Gravity: {swordGravity}");
        }
        else
        {
            Debug.LogWarning("⚠️ BombObject script not found! Using fallback...");
            
            // Fallback: chỉ set velocity nếu không có BombObject script
            Rigidbody2D bombRb = newBomb.GetComponent<Rigidbody2D>();
            if (bombRb != null)
            {
                Vector2 throwVelocity = GetThrowVelocity();
                bombRb.linearVelocity = throwVelocity;
                bombRb.gravityScale = swordGravity;
                
                Debug.Log($"Fallback: Set velocity {throwVelocity}, gravity {swordGravity}");
            }
            else
            {
                Debug.LogError("❌ Bomb prefab MUST have Rigidbody2D component!");
                Debug.LogError("Please add: Rigidbody2D (Dynamic) + CircleCollider2D to your bomb prefab!");
            }
            
            // Tự hủy sau 5 giây
            Destroy(newBomb, 5f);
        }

        // Đặt kỹ năng vào cooldown
        lastBombTime = Time.time;
    }

    private Vector2 GetThrowVelocity()
    {
        Vector2 velocity = confirmedDirection * (currentThrowPower * 10);
        Debug.Log($"Calculated velocity: {velocity} (direction: {confirmedDirection}, power: {currentThrowPower})");
        return velocity;
    }

    public bool IsOnCooldown()
    {
        return Time.time < lastBombTime + bombCooldown;
    }

    public float GetCooldownRemaining()
    {
        float remaining = (lastBombTime + bombCooldown) - Time.time;
        return Mathf.Max(0, remaining);
    }
}
