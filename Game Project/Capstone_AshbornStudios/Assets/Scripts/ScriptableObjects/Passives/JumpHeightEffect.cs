using UnityEngine;

[CreateAssetMenu(fileName = "JumpHeightEffect", menuName = "Scriptable Objects/GemPassive/JumpHeightEffect")]
public class JumpHeightEffect : GemPassive
{
    public float jumpHeightMultipler = 1.25f;

    public override void Initialize(PlayerController playerController)
    {
        base.Initialize(playerController);
        player.jumpForce *= jumpHeightMultipler;
    }

    public override void Unequip()
    {
        player.jumpForce /= jumpHeightMultipler;
        base.Unequip();
    }
}
