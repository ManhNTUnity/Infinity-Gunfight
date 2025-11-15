using UnityEngine;

public class BombObject : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool hasExploded = false;
    
    [Header("Bomb Settings")]
    [SerializeField] private float flightTime = 2f; // Thời gian bay (2 giây)
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private int damage = 50;
    [SerializeField] private GameObject explosionEffect;
    
    private float spawnTime;
    private Vector2 targetPosition;
    private bool hasTarget = false;
    private bool isSetup = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("❌ BombObject: Rigidbody2D not found! Adding one...");
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        
        Debug.Log("BombObject Awake - Rigidbody2D initialized");
    }

    private void OnEnable()
    {
        // Reset state khi bomb được enable
        hasExploded = false;
        isSetup = false;
        spawnTime = Time.time;
        
        Debug.Log($"BombObject enabled at position: {transform.position}");
    }

    private void Start()
    {
        spawnTime = Time.time;
        Debug.Log($"✅ BombObject started at: {transform.position}, Active: {gameObject.activeSelf}");
    }

    private void Update()
    {
        if (!isSetup)
        {
            // Chờ setup
            return;
        }
        
        // ✅ TỰ DESTROY SAU 2 GIÂY BAY
        float timeFlying = Time.time - spawnTime;
        if (timeFlying >= flightTime)
        {
            Debug.Log($"⏱️ Bomb flew for {timeFlying:F2}s (limit: {flightTime}s), destroying...");
            DestroyBomb();
        }
        
        // Debug thời gian bay mỗi 30 frames
        if (Time.frameCount % 30 == 0)
        {
            float remaining = flightTime - timeFlying;
            Debug.Log($"⏰ Bomb flying time: {timeFlying:F2}s / {flightTime}s (remaining: {remaining:F2}s)");
        }
    }

    public void Setup(Vector2 velocity, float gravity, Vector2 destination)
    {
        if (rb == null)
        {
            Debug.LogError("Cannot setup bomb - Rigidbody2D is null!");
            return;
        }
        
        rb.linearVelocity = velocity;
        rb.gravityScale = gravity;
        
        targetPosition = destination;
        hasTarget = true;
        isSetup = true;
        
        Debug.Log($"✅ Bomb setup complete!");
        Debug.Log($"   Velocity: {velocity}");
        Debug.Log($"   Gravity: {gravity}");
        Debug.Log($"   Target: {destination}");
        Debug.Log($"   Flight time: {flightTime}s");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"💥 Bomb collided with: {collision.gameObject.name} (Tag: {collision.gameObject.tag})");
        
        // ✅ DESTROY KHI VA CHẠM VỚI ENEMY
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log($"🎯 Hit enemy: {collision.gameObject.name} - Destroying bomb and dealing damage!");
            Explode();
        }
        else
        {
            // Va chạm với vật thể khác (ground, wall...) cũng nổ
            Debug.Log($"💥 Hit {collision.gameObject.name} - Exploding!");
            Explode();
        }
    }

    private void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        Debug.Log($"💣💥 Bomb EXPLODED at: {transform.position}");

        // Tạo hiệu ứng nổ
        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(effect, 2f); // Tự hủy effect sau 2s
            Debug.Log("✨ Explosion effect spawned");
        }

        // Tìm và gây damage cho enemies trong bán kính
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        Debug.Log($"🔍 Explosion checked {hits.Length} objects in radius {explosionRadius}");
        
        int enemiesHit = 0;
        foreach (var hit in hits)
        {
            Debug.Log($"   Hit object: {hit.name} (Tag: {hit.tag})");
            
            // Xử lý damage cho enemies
            if (hit.CompareTag("Enemy"))
            {
                enemiesHit++;
                Debug.Log($"⚔️ Damaged enemy: {hit.name} (-{damage} HP)");
                // TODO: Gọi hàm TakeDamage của enemy
                // var enemy = hit.GetComponent<Enemy>();
                // if (enemy != null) enemy.TakeDamage(damage);
            }
        }
        
        Debug.Log($"💀 Total enemies hit: {enemiesHit}");

        // Hủy bomb
        Destroy(gameObject);
    }

    // Hủy bomb mà không nổ (khi hết thời gian bay)
    private void DestroyBomb()
    {
        if (hasExploded) return;
        hasExploded = true;
        
        Debug.Log($"🗑️ Bomb destroyed (flew for {flightTime}s)");
        
        // Có thể thêm hiệu ứng nhỏ khi bomb biến mất
        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(effect, 1f);
        }
        
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        // Vẽ bán kính nổ
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
        
        // Vẽ line đến target
        if (hasTarget)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, targetPosition);
            Gizmos.DrawWireSphere(targetPosition, 0.3f);
        }
        
        // Vẽ velocity direction
        if (rb != null && Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position, rb.linearVelocity.normalized * 2f);
        }
    }
}
