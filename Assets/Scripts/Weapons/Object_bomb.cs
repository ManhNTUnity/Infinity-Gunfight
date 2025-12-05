using UnityEngine;

public class Object_bomb : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public GameObject vfxBang;
    public float damageBomb = 100f;

    private bool exploded;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        exploded = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (exploded) return;

        if (collision.CompareTag("Enemy") || collision.CompareTag("Wall"))
        {
            exploded = true;

            // Play animation
            if (anim != null)
            {
                anim.SetBool("bang", true);
            }

            // Stop physics movement
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Static;
                rb.linearVelocity = Vector2.zero;
            }

            // Spawn VFX ngay tại thời điểm nổ
            if (vfxBang != null)
            {
                AudioManager.instance.PlaySFX(4);
                GameObject vfx = Instantiate(vfxBang, transform.position, Quaternion.identity);
                Destroy(vfx, 2f); // Tự hủy VFX sau 2 giây (tùy chỉnh)
            }

            // Hủy bomb sau một chút để animation có thể phát
            Destroy(gameObject, 0.1f);
        }
    }
}