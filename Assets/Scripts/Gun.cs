using Unity.VisualScripting;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public float rotateOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public virtual void Update()
    {
        RotateGun();
    }

    public virtual void RotateGun()
    {
        Vector3 mousePos = Input.mousePosition;
        if (mousePos.x < 0 || mousePos.x > Screen.width ||
            mousePos.y < 0 || mousePos.y > Screen.height)
        {
            return;
        }

        mousePos.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector3 dir = mouseWorldPos - transform.position;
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
}
