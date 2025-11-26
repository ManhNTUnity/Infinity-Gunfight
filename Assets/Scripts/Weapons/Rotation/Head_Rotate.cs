    using NPC;
    using UnityEngine;

    public class Head_Rotate : RotationEntity
{
        [SerializeField] private NPCController npcController;
        
        public override void Update()
        {
            base.Update();
        }

        public override void RotateEntity(float angle)
        {
            bool flip = angle < -90f || angle > 90f;
            float newOffset = flip ? 170f : 10f;
            Vector3 newScale = flip ? new Vector3(-3, 3, 3) : new Vector3(3, 3, 3);

            if (rotateOffset != newOffset)
                rotateOffset = newOffset;
            if (transform.localScale != newScale)
                transform.localScale = newScale;

            npcController?.FlipBodyToLookDirection(flip);
            
            // Xoay đầu theo góc cụ thể       
            if (angle < -30f && angle > -150f)
            {
                transform.rotation = Quaternion.Euler(0, 0, flip ? 20f : -20f);
            }
            else if (angle < 170f && angle > 10f)
            {
                transform.rotation = Quaternion.Euler(0, 0, flip ? -25f : 25f);
            }
        }
    }
