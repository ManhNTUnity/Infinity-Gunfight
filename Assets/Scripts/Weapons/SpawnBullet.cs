using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.WSA;

public class SpawnBullet : MonoBehaviour
{
    public Animator anim;
    private Coroutine muzzleflashesCoroutine;
    private float OnMuzzleFlashesDuration = 0.1f;
    [Space]
    [SerializeField] public Transform positionSpawn;
    [SerializeField] private GameObject prefab;
    [SerializeField] public List<GameObject> pool;
    
    [Header("Ammo Settings")]
    public int bulletsCnt = 7; // Số đạn hiện tại
    [SerializeField] private int maxBullets = 7; // Số đạn tối đa
    [SerializeField] private float reloadTime = 2f; // Thời gian nạp đạn (2 giây)
    // Độ lệch (tính bằng độ). Ví dụ: 5 độ
    public float spreadAngle = 5f;
    public float randomSpread; 

    private bool isReloading = false; // Đang nạp đạn?
    private float reloadStartTime; // Thời điểm bắt đầu nạp
    
    public InputSystem_Actions input;
    
    // ✅ CONTAINER CHO TẤT CẢ CÁC VIÊN ĐẠN
    private Transform bulletContainer;

    public GameObject containerObj;

    [Header("Recoil Settings")]
    [SerializeField] private float recoilForce = 2f; // Lực giật lùi
    private Rigidbody2D playerRb; // RigidBody của Player để áp lực giật

    public void Awake()
    {
        input = new InputSystem_Actions();
        input.Enable();
        pool = new List<GameObject>();
        anim = GetComponent<Animator>();

        // ✅ TẠO GAMEOBJECT CONTAINER ĐỂ CHỨA TẤT CẢ ĐẠN
        CreateBulletContainer();

        // Lấy Rigidbody2D của Player (ở parent)
        playerRb = GetComponentInParent<Rigidbody2D>();
    }
    
    private void CreateBulletContainer()
    {
        bulletContainer = containerObj.transform;
    }

    public void Update()
    {
        CanReload();
        if (isReloading)
        {
            // Đang nạp đạn, đợi đủ 2 giây
            if (Time.time >= reloadStartTime + reloadTime)
            {
                FinishReload();
            }
            return; // Không thể bắn khi đang reload
        }
        
        if (input.Player.Attack.WasPressedThisFrame())
        {
            if (bulletsCnt > 0)
            {
                AudioManager.instance.PlaySFX(0); // Phát âm thanh bắn đạn
                ShotingBullet();
                PlayMuzzleFlashes();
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

    private void CanReload()
    {
        if (input.Player.ReloadBullet.WasCompletedThisFrame() && bulletsCnt != maxBullets)
        {
            StartReload();
        }
    }


    private void ShotingBullet()
    {
        // Spawn bullet và lấy hướng bắn để tính recoil
        GameObject bulletGo = SpawnerPrefab();
        bulletsCnt--; // Giảm đạn
        
        // Áp lực giật lùi cho Player theo hướng ngược lại hướng đạn
        var bulletScript = bulletGo != null ? bulletGo.GetComponent<Bullet>() : null;
        if (bulletScript != null)
        {
            ApplyRecoil(-bulletScript.directionBullet);
        }
        
        // ✅ NẾU HẾT ĐẠN → TỰ ĐỘNG RELOAD
        if (bulletsCnt <= 0)
        {
            StartReload();
        }
    }

    private void ApplyRecoil(Vector2 direction)
    {
        if (playerRb == null) { playerRb = GetComponentInParent<Rigidbody2D>(); }
        if (playerRb == null) return;

        if (direction.sqrMagnitude > 0.0001f)
        {
            playerRb.AddForce(direction.normalized * recoilForce, ForceMode2D.Impulse);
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
    }

    public GameObject SpawnerPrefab()
    {
        GameObject bulletNew = GetObject();
        if (bulletNew == null)
        {
            // Nếu không lấy được object từ pool và prefab null → không thể spawn
            if (prefab == null) return null;
            bulletNew = Instantiate(prefab);
        }

        bulletNew.transform.position = positionSpawn.position;
        bulletNew.transform.rotation = positionSpawn.rotation;
        
        // ✅ ĐẶT PARENT LÀ BULLET CONTAINER
        if (bulletContainer != null)
            bulletNew.transform.SetParent(bulletContainer);
        
        var bulletScript = bulletNew.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.InitDirection();
        return bulletNew;
    }

    public void NPCShooting(Vector2 targetPosition, bool isBurst = false)
    {
        if (isReloading || bulletsCnt <= 0) 
        {
            if (bulletsCnt <= 0 && !isBurst) StartReload();
            return; 
        }

        SpawnerPrefab(targetPosition);
        bulletsCnt--; 

        if (bulletsCnt <= 0) StartReload();
    }
    
    public GameObject SpawnerPrefab(Vector3 targetPosition)
    {
        GameObject bulletNew = GetObject();
        bulletNew.transform.position = positionSpawn.position;
        bulletNew.transform.rotation = positionSpawn.rotation;
    
        bulletNew.transform.SetParent(bulletContainer);
    
        var bulletScript = bulletNew.GetComponent<Bullet>();
        if (bulletScript == null) return bulletNew;
        
        bulletScript.spawnBullet = this;
        bulletScript.isNPC = true;
        bulletScript.npcTargetPosition = targetPosition;
        bulletScript.InitDirection(targetPosition);
        return bulletNew;
    }

    public GameObject GetObject()
    {
        // Dọn pool: loại bỏ các entry đã bị destroy/null
        if (pool != null && pool.Count > 0)
        {
            // Xóa các phần tử null trước
            for (int i = pool.Count - 1; i >= 0; i--)
            {
                if (pool[i] == null)
                {
                    pool.RemoveAt(i);
                }
            }
        }

        if (pool != null && pool.Count > 0)
        {
            // Lấy phần tử đầu tiên còn hợp lệ
            GameObject obj = null;
            while (pool.Count > 0 && obj == null)
            {
                obj = pool[0];
                pool.RemoveAt(0);
                if (obj == null) { continue; }
            }

            if (obj != null)
            {
                obj.SetActive(true);
                return obj;
            }
        }
        
        // ✅ KHI TẠO MỚI CŨNG ĐẶT PARENT NGAY
        if (prefab == null) return null;
        GameObject newBullet = Instantiate(prefab);
        if (bulletContainer != null)
            newBullet.transform.SetParent(bulletContainer);
        return newBullet;
    }

    public void ReturnObject(GameObject obj)
    {
        // Không thêm obj đã bị destroy
        if (obj == null) return;
        obj.SetActive(false);
        
        if (pool == null) pool = new List<GameObject>();
        // Tránh thêm trùng lặp
        if (!pool.Contains(obj))
        {
            pool.Add(obj);
        }
    }
    
    // ✅ THÊM PROPERTY ĐỂ CHECK TỪ BÊN NGOÀI
    public bool IsReloading => isReloading;
    
    public float GetReloadProgress()
    {
        if (!isReloading) return 1f;
        
        float elapsed = Time.time - reloadStartTime;
        return Mathf.Clamp01(elapsed / reloadTime);
    }


    public void PlayMuzzleFlashes()
    {
        if (muzzleflashesCoroutine != null)
            StopCoroutine(muzzleflashesCoroutine);

        muzzleflashesCoroutine = StartCoroutine(OnMuzzleFlashesCo());
    }

    private IEnumerator OnMuzzleFlashesCo()
    {
        anim.SetBool("shot", true);

        yield return new WaitForSeconds(OnMuzzleFlashesDuration);

        anim.SetBool("shot", false);

    }
}