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
        if (Input.mousePosition.x < 0 || Input.mousePosition.x > Screen.width ||
            Input.mousePosition.y < 0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }

        Vector3 mouseScreenPosition = Input.mousePosition;
        mouseScreenPosition.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        Vector3 displacement = mouseWorldPosition - transform.position;
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);
        RotateEntity(angle);
        // Lật theo trục Y (localScale.x) khi góc vượt quá 90 hoặc nhỏ hơn -90

    }

    public virtual void RotateEntity(float angle)
    {
        if (angle < -90 || angle > 90)
        {
            rotateOffset = 215f;
            transform.localScale = new Vector3(-3, 3, 3); // Lật ngang
        }
        else
        {
            rotateOffset = -35f;
            transform.localScale = new Vector3(3, 3, 3); // Bình thường
        }
    }
}
