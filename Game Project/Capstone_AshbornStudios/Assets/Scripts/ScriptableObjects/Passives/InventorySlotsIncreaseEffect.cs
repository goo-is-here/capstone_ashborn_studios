using UnityEngine;

[CreateAssetMenu(fileName = "InventorySlotsIncreaseEffect", menuName = "Scriptable Objects/GemPassive/InventorySlotsIncreaseEffect")]
public class InventorySlotsIncreaseEffect : GemPassive
{
    public int inventorySlotsIncreaseAmount = 2;

    public override void Initialize(PlayerController playerController)
    {
        base.Initialize(playerController);
        player.inventory.GetComponent<characterInventory>().increaseNumInventorySlots(inventorySlotsIncreaseAmount);
    }

    public override void Unequip()
    {
        player.inventory.GetComponent<characterInventory>().increaseNumInventorySlots(-inventorySlotsIncreaseAmount);
        base.Unequip();
    }
}
