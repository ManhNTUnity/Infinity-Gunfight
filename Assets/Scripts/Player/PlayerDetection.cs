using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    [SerializeField] private float radius; 
    [SerializeField] private LayerMask targetLayer;
    
    [Header("Detection Info")]
    public Collider2D[] enemiesList; // Danh sách enemies được phát hiện (public)
    public Transform nearestEnemy; // Enemy gần nhất

    [Header("Tag Settings")]
    [SerializeField] private bool useTagFilter = false; // Bật/tắt lọc theo tag
    [SerializeField] private string enemyTag = "Enemy"; // Tag để lọc (nếu bật)
    
    private void Update()
    {
        DetectEnemy();
    }
    
    private void DetectEnemy()
    {
        enemiesList = Physics2D.OverlapCircleAll(transform.position, radius, targetLayer);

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
            // Chỉ kiểm tra tag nếu useTagFilter = true
            if (useTagFilter && !enemy.CompareTag(enemyTag)) 
                continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);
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
        Gizmos.DrawWireSphere(transform.position, radius);
        
        // Vẽ line đến enemy gần nhất
        if (nearestEnemy != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, nearestEnemy.position);
        }
    }
}
