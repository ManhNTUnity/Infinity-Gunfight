using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 1;
    public float timeDelayShot = 2f;

    public Vector2 directionBullet;
    public SpawnBullet spawnBullet;
    private RotationEntity rotationEntity;
    private Player player;

    [Header("VFX")]
    public GameObject hitEffect;


    public virtual void Awake()
    {
        spawnBullet = FindAnyObjectByType<SpawnBullet>(); // Tìm component SpawnBullet trong scene
        rotationEntity = FindAnyObjectByType<RotationEntity>();
        player = FindAnyObjectByType<Player>();
    }


    public virtual void Start()
    {
        InitDirection();
    }

    public virtual void Update()
    {
        // Di chuyển theo hướng X-Y
        transform.Translate((Vector3)directionBullet * speed * Time.deltaTime, Space.World);
        if (Vector3.Distance(transform.position, spawnBullet.positionSpawn.position) >= 40f)
        {
            ReturnObject(gameObject);
        }
        
    }

    public void InitDirection()
    {
        Vector3 spawnPos = spawnBullet.positionSpawn.position;
        Vector2 from = new Vector2(spawnPos.x, spawnPos.y);
        Vector2 to;

        // Kiểm tra xem có enemy không (từ RotationEntity)
        if (rotationEntity != null && rotationEntity.GetComponent<RotationEntity>().nearestEnemy != null)
        {
            // Có enemy: bắn theo hướng enemy
            Transform nearestEnemy = rotationEntity.GetComponent<RotationEntity>().nearestEnemy;
            to = new Vector2(nearestEnemy.position.x, nearestEnemy.position.y);
        }
        else if (player != null)
        {
            // Không có enemy: bắn theo hướng di chuyển của player
            if (player.facingDir == 1)
                to = from + Vector2.right;
            else if (player.facingDir == -1)
                to = from + Vector2.left;
            else
            {
                // Không có input: bắn theo rotation hiện tại của gun
                Vector3 gunForward = spawnBullet.positionSpawn.right;
                to = from + new Vector2(gunForward.x, gunForward.y);
            }
        }
        else
        {
            // Fallback: bắn theo rotation của gun
            Vector3 gunForward = spawnBullet.positionSpawn.right;
            to = from + new Vector2(gunForward.x, gunForward.y);
        }

        directionBullet = (to - from).normalized;
        
        // ✅ XOAY SPRITE CỦA ĐẠN THEO HƯỚNG BAY
        RotateBulletSprite();
    }
    
    private void RotateBulletSprite()
    {
        // Tính góc quay từ vector hướng bay (directionBullet)
        float angle = Mathf.Atan2(directionBullet.y, directionBullet.x) * Mathf.Rad2Deg;
        
        // Xoay sprite của đạn theo góc tính được
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        spawnBullet.pool.Add(obj);
    }

    public virtual void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.CompareTag("Wall") || collision.CompareTag("Enemy"))
        {
            // Tính điểm va chạm gần nhất giữa collider và vị trí viên đạn
            Vector2 contactPoint = collision.ClosestPoint(transform.position);

            // VFX tại đúng vị trí va chạm
            if (hitEffect != null)
            {
                Instantiate(hitEffect, contactPoint, Quaternion.identity);
            }

            // Trả đạn về pool sau khi spawn VFX
            ReturnObject(transform.gameObject);
        }
    }
}
