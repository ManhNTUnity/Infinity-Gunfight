using UnityEngine;

public class Head : Gun
{
    override public void Update()
    {
        base.Update();
    }

    public override void RotateEntity(float angle)
    {
        if (angle < -90 || angle > 90)
        {
            rotateOffset = 180f;

            transform.localScale = new Vector3(-3, 3, 3); // Lật ngang
        }
        else
        {
            rotateOffset = 0f;
            transform.localScale = new Vector3(3, 3, 3); // Bình thường
        }
    }



}
