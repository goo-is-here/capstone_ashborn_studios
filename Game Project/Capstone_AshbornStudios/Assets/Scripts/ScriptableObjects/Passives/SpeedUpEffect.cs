using UnityEngine;

[CreateAssetMenu(fileName = "SpeedUpEffect", menuName = "Scriptable Objects/GemPassive/SpeedUpEffect")]
public class SpeedUpEffect : GemPassive
{
    public float moveSpeedMultiplier = 2f;

    public override void Initialize(PlayerController playerController)
    {
        base.Initialize(playerController);
        player.sprintSpeed *= moveSpeedMultiplier;
    }

    public override void Unequip()
    {
        player.sprintSpeed /= moveSpeedMultiplier;
        base.Unequip();
    }
}
