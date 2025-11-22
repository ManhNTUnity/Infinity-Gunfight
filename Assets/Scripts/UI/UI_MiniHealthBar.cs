using UnityEngine;

public class UI_MiniHealthBar : MonoBehaviour
{
    private Entity cachedEntity; // ✅ Cache entity reference
    
    private void OnEnable()
    {
        cachedEntity = GetComponentInParent<Entity>();
        
        if (cachedEntity != null)
        {
            cachedEntity.OnFlipped += HandleFlip;
        }
        else
        {
            Debug.LogWarning($"UI_MiniHealthBar on '{gameObject.name}': Entity component not found in parent hierarchy!");
        }
    }

    private void OnDisable()
    {
        if (cachedEntity != null)
        {
            cachedEntity.OnFlipped -= HandleFlip;
        }
    }

    private void HandleFlip() => transform.rotation = Quaternion.identity;
}
