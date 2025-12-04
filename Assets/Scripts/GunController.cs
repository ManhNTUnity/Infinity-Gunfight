using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("References")] public Player player;
    public Transform firePoint;

    [Header("Targeting")] public float detectRadius = 8f;
    public LayerMask enemyLayer;

    public float fireRate = 0.2f;
    private float nextFireTime;

    [SerializeField] private SpriteRenderer spriteRenderer;
    private Transform currentEnemy;

    private void Update()
    {
        DetectEnemy();
    }

    public Vector2 GetShootDirection()
    {
        if (currentEnemy != null)
        {
            Debug.Log("Manh --- Check Detected enemy");
            return (currentEnemy.position - firePoint.position).normalized;
        }

        return new Vector2(player.facingDir, 0f);
    }

    private void DetectEnemy()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectRadius, enemyLayer);
        currentEnemy = hit ? hit.transform : null;

        RotateGun();
    }

    private void RotateGun()
    {
        Vector2 dir;

        if (currentEnemy != null)
        {
            dir = currentEnemy.position - firePoint.position;
        }
        else
        {
            dir = new Vector2(player.facingDir, 0f);
        }

        var baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        var angleOffset = (player.facingDir == 1) ? -30f : 30f;
        var finalAngle = baseAngle + angleOffset;

        transform.rotation = Quaternion.Euler(0, 0, finalAngle);

        var isFlip = player.facingDir == -1;
        spriteRenderer.flipY = isFlip;
        ResetTransformFirePoint(isFlip);
    }

    private void ResetTransformFirePoint(bool isFlip)
    {
        if (!isFlip)
        {
            firePoint.localRotation = Quaternion.Euler(0f, 0f, 30f);
            firePoint.localPosition = new Vector3(0.5f, 0.25f, 0f);
        }
        else
        {
            firePoint.localRotation = Quaternion.Euler(180f, 0f, 30f);
            firePoint.localPosition = new Vector3(0.45f, -0.25f, 0f);
        }
    }
}

