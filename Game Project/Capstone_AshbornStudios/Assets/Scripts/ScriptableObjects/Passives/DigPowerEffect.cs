using UnityEngine;

[CreateAssetMenu(fileName = "DigPowerEffect", menuName = "Scriptable Objects/GemPassive/DigPowerEffect")]
public class DigPowerEffect : GemPassive
{
    public float digPowerModifier = 1.1f;

    public override void Initialize(PlayerController playerController)
    {
        base.Initialize(playerController);
        player.diggingRange *= digPowerModifier;
    }

    public override void Unequip()
    {
        player.diggingRange /= digPowerModifier;
        base.Unequip();
    }
}
