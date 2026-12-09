using UnityEngine;

[CreateAssetMenu(fileName = "ClimbSpeedEffect", menuName = "Scriptable Objects/GemPassive/ClimbSpeedEffect")]
public class ClimbSpeedEffect : GemPassive
{
    public float climbSpeedMultiplier = 1.15f;

    public override void Initialize(PlayerController playerController)
    {
        base.Initialize(playerController);
        player.climbForce *= climbSpeedMultiplier;
    }

    public override void Unequip()
    {
        player.jumpForce /= climbSpeedMultiplier;
        base.Unequip();
    }
}
