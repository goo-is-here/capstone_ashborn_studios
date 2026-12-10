using UnityEngine;

public class SpawnMineralPopup : MonoBehaviour
{
    [Header("Refrences")]
    public Transform popupContainer;
    public GameObject popupPrefab;

    public void DisplayCollectible(string itemName, int numCollected)
    {
        GameObject newPopup = Instantiate(popupPrefab, popupContainer);

        MineralPopup popupScript = newPopup.GetComponent<MineralPopup>();
        popupScript.SpawnPopup(itemName, numCollected);
    }


}
