using UnityEngine;

public class Object_bomb : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.CompareTag("Wall") )
        {
            anim.SetBool("bang",true);
            rb.bodyType= RigidbodyType2D.Static;
            Destroy(gameObject, 0.25f);
        }
    }
}
