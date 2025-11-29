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

    [Header("NPC Settings")]
    public bool isNPC;
    public Vector2 npcTargetPosition;

    [Header("VFX")]
    public GameObject hitEffect;


    public virtual void Awake()
    {
        spawnBullet = FindAnyObjectByType<SpawnBullet>();
        rotationEntity = FindAnyObjectByType<RotationEntity>();
        player = FindAnyObjectByType<Player>();
    }


    public virtual void Start()
    {
        if (isNPC)
            InitDirection(npcTargetPosition);
        else
            InitDirection();
    }


    public virtual void Update()
    {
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

        if (rotationEntity != null && rotationEntity.nearestEnemy != null)
        {
            Transform nearestEnemy = rotationEntity.nearestEnemy;
            to = new Vector2(nearestEnemy.position.x, nearestEnemy.position.y);
        }
        else if (player != null)
        {
            if (player.facingDir == 1)
                to = from + Vector2.right;
            else if (player.facingDir == -1)
                to = from + Vector2.left;
            else
            {
                Vector3 gunForward = spawnBullet.positionSpawn.right;
                to = from + new Vector2(gunForward.x, gunForward.y);
            }
        }
        else
        {
            Vector3 gunForward = spawnBullet.positionSpawn.right;
            to = from + new Vector2(gunForward.x, gunForward.y);
        }

        // Hướng cơ bản
        Vector2 baseDir = (to - from).normalized;

        // Thêm độ lệch ngẫu nhiên theo góc (spread)
        float spreadAngle = spawnBullet != null ? spawnBullet.spreadAngle : 0f;
        if (spreadAngle != 0f)
        {
            float randomAngle = Random.Range(-spreadAngle, spreadAngle);
            // Xoay vector hướng theo góc ngẫu nhiên trên trục Z
            baseDir = (Vector2)(Quaternion.AngleAxis(randomAngle, Vector3.forward) * baseDir);
        }

        directionBullet = baseDir.normalized;
        
        // ✅ XOAY SPRITE CỦA ĐẠN THEO HƯỚNG BAY
        RotateBulletSprite();
    }


    public void InitDirection(Vector2 targetPosition)
    {
        Vector2 from = transform.position;
        directionBullet = (targetPosition - from).normalized;
        RotateBulletSprite();
    }


    private void RotateBulletSprite()
    {
        float angle = Mathf.Atan2(directionBullet.y, directionBullet.x) * Mathf.Rad2Deg;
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
            Vector2 contactPoint = collision.ClosestPoint(transform.position);

            if (hitEffect != null)
                Instantiate(hitEffect, contactPoint, Quaternion.identity);

            ReturnObject(gameObject);
        }
    }
}
