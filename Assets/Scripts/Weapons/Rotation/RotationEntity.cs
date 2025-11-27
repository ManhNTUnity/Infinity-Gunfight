using UnityEngine;

public class RotationEntity : MonoBehaviour
{
    [SerializeField] private float radiusCheckEnemy = 15f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Detection Info")]
    public Collider2D[] enemiesList; // Danh sách enemies được phát hiện (public)
    public Transform nearestEnemy { get; private set; } // ← Thay đổi thành public property

    [Header("Tag Settings")]
    [SerializeField] private bool useTagFilter = false; // Bật/tắt lọc theo tag
    [SerializeField] private string enemyTag = "Enemy"; // Tag để lọc (nếu bật)

    [Header("Player Reference")]
    protected Player player; // Reference đến Player để lấy moveInput

    public float rotateOffset;
    public Transform checkEnemy;

    public virtual void Awake()
    {
        player = GetComponentInParent<Player>();

        if (player == null)
        {
            Debug.LogError("RotationEntity: Player component not found!");
        }
    }

    public virtual void Update()
    {
        DetectEnemy();
        RotateGun();
    }

    public virtual void RotateGun()
    {
        Vector3 mousePos;

        // Kiểm tra null trước khi sử dụng
        if (nearestEnemy == null)
        {
            // Sử dụng moveInput từ Player
            if (player != null && player.moveInput.x > 0)
                mousePos = transform.position + Vector3.right;
            else if (player != null && player.moveInput.x < 0)
                mousePos = transform.position + Vector3.left;
            else
                return; // Không có input, giữ nguyên rotation
        }
        else
        {
            mousePos = nearestEnemy.position;
        }

        Vector3 dir = mousePos - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);
        RotateEntity(angle);
    }

    public virtual void RotateEntity(float angle)
    {
        bool flip = angle < -90f || angle > 90f;
        float newOffset = flip ? 210f : -30f;
        Vector3 newScale = flip ? new Vector3(-3, 3, 3) : new Vector3(3, 3, 3);

        if (rotateOffset != newOffset)
            rotateOffset = newOffset;
        if (transform.localScale != newScale)
            transform.localScale = newScale;
    }

    private void DetectEnemy()
    {
        enemiesList = Physics2D.OverlapCircleAll(checkEnemy.position, radiusCheckEnemy, targetLayer);

        if (enemiesList.Length <= 0)
        {
            nearestEnemy = null;
            return;
        }

        // Tìm enemy gần nhất
        float minDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (var enemy in enemiesList)
        {
            if (enemy == null) continue;

            // Chỉ kiểm tra tag nếu useTagFilter = true
            if (useTagFilter && !enemy.CompareTag(enemyTag))
                continue;

            float distance = Vector2.Distance(checkEnemy.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy.transform;
            }
        }

        nearestEnemy = closest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(checkEnemy.position, radiusCheckEnemy);

        // Vẽ line đến enemy gần nhất
        if (nearestEnemy != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(checkEnemy.position, nearestEnemy.position);
        }
    }
}