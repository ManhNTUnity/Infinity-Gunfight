using System.Collections;
using UnityEngine;

// Unity Script | 0 references
public class Entity_VFX : MonoBehaviour
{
    public SpriteRenderer srBody;
    public SpriteRenderer srHead;
    public GameObject dieVFX;

    [Header("On Damage VFX")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageVfxDuration = .2f;
    private Material originalMaterialHead;
    private Material originalMaterialBody;
    private Coroutine onDamageVfxCoroutine;

    // Unity Message | 0 references
    private void Awake()
    {
        originalMaterialBody = srBody.material;
        originalMaterialHead = srHead.material;

    }

    // 0 references
    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null)
            StopCoroutine(onDamageVfxCoroutine);

        onDamageVfxCoroutine = StartCoroutine(OnDamageVfxCo());
    }

    // 1 reference
    private IEnumerator OnDamageVfxCo()
    {
        srBody.material = onDamageMaterial;
        srHead.material = onDamageMaterial;

        yield return new WaitForSeconds(onDamageVfxDuration);

        srBody.material = originalMaterialBody;
        srHead.material = originalMaterialHead;

    }

    public void PlayDieVFX()
    {
        Instantiate(dieVFX, transform.position, Quaternion.identity);
    }
}