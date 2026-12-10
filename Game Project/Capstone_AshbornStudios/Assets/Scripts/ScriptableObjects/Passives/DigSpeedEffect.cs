using UnityEngine;

[CreateAssetMenu(fileName = "DigSpeedEffect", menuName = "Scriptable Objects/GemPassive/DigSpeedEffect")]
public class DigSpeedEffect : GemPassive
{
    public float digSpeedModifier = 0.9f;

    public override void Initialize(PlayerController playerController)
    {
        base.Initialize(playerController);
        player.mineSpeed *= digSpeedModifier;
        player.anim.SetFloat("DigSpeedModifier", player.mineAnimSpeed / digSpeedModifier);
    }

    public override void Unequip()
    {
        player.mineSpeed /= digSpeedModifier;
        player.anim.SetFloat("DigSpeedModifier", player.mineAnimSpeed * digSpeedModifier);
        base.Unequip();
    }
}
