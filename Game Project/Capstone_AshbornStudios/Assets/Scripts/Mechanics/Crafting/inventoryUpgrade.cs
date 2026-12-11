using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
public class inventoryUpgrade : MonoBehaviour
{
    [SerializeField] storeScript store;
    characterInventory player;
    GameObject[] slots;
    TextMeshProUGUI moleText;
    [Header("Inventory Preview")]
    [SerializeField] Image nextInventoryImage;
    [SerializeField] Sprite[] inventoryTierSprites;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moleText = store.moleText;
        player = GameObject.FindGameObjectWithTag("Inventory").GetComponent<characterInventory>();

        updateInventoryPreview();
    }
    public void updateInventoryPreview()
    {
        if (nextInventoryImage == null || store == null)
            return;

        if (store.currentInventory + 1 < inventoryTierSprites.Length)
        {
            nextInventoryImage.sprite = inventoryTierSprites[store.currentInventory + 1];
            nextInventoryImage.gameObject.SetActive(true);
        }
        else
        {
            nextInventoryImage.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    public void inventoryUpgradeAction()
    {

        if (store.currentInventory < store.inventoryUpgrade.Count)
        {
            store.removeItems(store.inventoryUpgrade[store.currentInventory]);

            player.numSlots += store.inventoryUpgrade[store.currentInventory].slotsToAdd;

            hideRecipe();

            store.currentInventory++;

            updateInventoryPreview();

            store.clearText();
            store.buyItem();

            showRecipe();
        }
    }
    public void showRecipe()
    {
        hideRecipe();

        if (store.currentInventory < store.inventoryUpgrade.Count)
        {
            StartCoroutine(talkingMole(store.inventoryUpgrade[store.currentInventory].moleComment));
            slots = new GameObject[store.inventoryUpgrade[store.currentInventory].recipe.Length];
            for (int i = 0; i < store.inventoryUpgrade[store.currentInventory].recipe.Length; i++)
            {
                GameObject slot = Instantiate(store.recipeIngredient, store.recipeHolder.transform);
                string text = store.getAmount(store.inventoryUpgrade[store.currentInventory].recipe[i]);
                slots[i] = slot;
                slot.GetComponent<recipeHolder>().setText(text);
                slot.GetComponent<recipeHolder>().setImage(store.inventoryUpgrade[store.currentInventory].recipe[i].icon);
            }
        }

        if (!gameObject.GetComponent<Button>().interactable)
        {
            store.invalidAction();
        }

    }
    public void hideRecipe()
    {
        StopAllCoroutines();

        if (slots == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                Destroy(slots[i]);
            }
        }

        slots = null;
    }
    IEnumerator talkingMole(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            moleText.text = moleText.text + text[i];
            yield return new WaitForSeconds(0.01f);
        }
    }

}
