using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.WSA;

public class SpawnBullet : MonoBehaviour
{
    [SerializeField] public Transform positionSpawn;
    [SerializeField] private GameObject prefab;
    [SerializeField] public List<GameObject> pool;
    
    [Header("Ammo Settings")]
    public int bulletsCnt = 7; // Số đạn hiện tại
    [SerializeField] private int maxBullets = 7; // Số đạn tối đa
    [SerializeField] private float reloadTime = 2f; // Thời gian nạp đạn (2 giây)
    
    private bool isReloading = false; // Đang nạp đạn?
    private float reloadStartTime; // Thời điểm bắt đầu nạp
    
    public InputSystem_Actions input;
    
    // ✅ CONTAINER CHO TẤT CẢ CÁC VIÊN ĐẠN
    private Transform bulletContainer;

    public void Awake()
    {
        input = new InputSystem_Actions();
        input.Enable();
        pool = new List<GameObject>();
        
        // ✅ TẠO GAMEOBJECT CONTAINER ĐỂ CHỨA TẤT CẢ ĐẠN
        CreateBulletContainer();
    }
    
    private void CreateBulletContainer()
    {
        // Tìm container có sẵn hoặc tạo mới
        GameObject containerObj = GameObject.Find("--- Bullets Container ---");
        
        if (containerObj == null)
        {
            containerObj = new GameObject("--- Bullets Container ---");
        }
        
        bulletContainer = containerObj.transform;
    }

    public void Update()
    {
        if (isReloading)
        {
            // Đang nạp đạn, đợi đủ 2 giây
            if (Time.time >= reloadStartTime + reloadTime)
            {
                // Nạp đạn xong
                FinishReload();
            }
            return; // Không thể bắn khi đang reload
        }
        
        // ✅ BẮN ĐẠN
        if (input.Player.Attack.WasPressedThisFrame())
        {
            if (bulletsCnt > 0)
            {
                ShotingBullet();
            }
            else
            {
                // Hết đạn nhưng chưa reload → Bắt đầu reload
                if (!isReloading)
                {
                    StartReload();
                }
            }
        }
    }

    private void ShotingBullet()
    {
        SpawnerPrefab();
        bulletsCnt--; // Giảm đạn
        
        //Debug.Log($"🔫 Shot! Bullets left: {bulletsCnt}/{maxBullets}");
        
        // ✅ NẾU HẾT ĐẠN → TỰ ĐỘNG RELOAD
        if (bulletsCnt <= 0)
        {
            StartReload();
        }
    }

    private void StartReload()
    {
        isReloading = true;
        reloadStartTime = Time.time;
        
        //Debug.Log($"🔄 Reloading... (will take {reloadTime}s)");
    }

    private void FinishReload()
    {
        isReloading = false;
        bulletsCnt = maxBullets; // Nạp đầy đạn
        
        //Debug.Log($"✅ Reload complete! Bullets: {bulletsCnt}/{maxBullets}");
    }

    public GameObject SpawnerPrefab()
    {
        GameObject bulletNew = GetObject();
        bulletNew.transform.position = positionSpawn.position;
        bulletNew.transform.rotation = positionSpawn.rotation;
        
        // ✅ ĐẶT PARENT LÀ BULLET CONTAINER
        bulletNew.transform.SetParent(bulletContainer);
        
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
        
        // ✅ KHI TẠO MỚI CŨNG ĐẶT PARENT NGAY
        GameObject newBullet = Instantiate(prefab);
        newBullet.transform.SetParent(bulletContainer);
        return newBullet;
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        pool.Add(obj);
    }
    
    // ✅ THÊM PROPERTY ĐỂ CHECK TỪ BÊN NGOÀI
    public bool IsReloading => isReloading;
    
    public float GetReloadProgress()
    {
        if (!isReloading) return 1f;
        
        float elapsed = Time.time - reloadStartTime;
        return Mathf.Clamp01(elapsed / reloadTime);
    }
}