using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.WSA;

public class SpawnBullet : MonoBehaviour
{
    [SerializeField] public Transform positionSpawn;
    [SerializeField] private GameObject prefab;
    [SerializeField] public List<GameObject> pool;
    public InputSystem_Actions input;

    public void Awake()
    {
        input = new InputSystem_Actions();
        input.Enable();
        pool = new List<GameObject>();
    }

    public void Update()
    {
        if (input.Player.Attack.WasPressedThisFrame())
        {
            ShotingBullet();
        }
    }

    private void ShotingBullet()
    {
        SpawnerPrefab(); 
    }

    public GameObject SpawnerPrefab()
    {
        GameObject bulletNew = GetObject();
        bulletNew.transform.position = positionSpawn.position;
        bulletNew.transform.rotation = positionSpawn.rotation;
        var bulletScript = bulletNew.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.InitDirection();
        return bulletNew;
    }

    public GameObject GetObject()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool[0];
            pool.RemoveAt(0);
            obj.SetActive(true);
            return obj;
        }
        return Instantiate(prefab);
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        pool.Add(obj);
    }
}