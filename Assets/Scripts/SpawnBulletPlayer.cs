using UnityEngine;

public class SpawnBulletPlayer : SpawnBullet
{
    public InputSystem_Actions input;

    public override void Awake()
    {
        base.Awake();
        input = new InputSystem_Actions();
        input.Enable();

    }

    public override void Update()
    {
        base.Update();
        CanReload();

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
}
