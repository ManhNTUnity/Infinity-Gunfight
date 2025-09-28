using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 1;
    public float timeDelayShot = 2f;

    public Vector2 directionBullet;
    public SpawnBullet spawnBullet;

   
    public virtual void Awake()
    {
        spawnBullet = FindAnyObjectByType<SpawnBullet>();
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
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 spawnPos = spawnBullet.positionSpawn.position;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, spawnPos.z - Camera.main.transform.position.z)
        );
        Vector2 from = new Vector2(spawnPos.x, spawnPos.y);
        Vector2 to = new Vector2(mouseWorldPosition.x, mouseWorldPosition.y);
        directionBullet = (to - from).normalized;
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        spawnBullet.pool.Add(obj);
    }
}   