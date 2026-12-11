using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
public class toolUpgrade : MonoBehaviour
{
    [SerializeField] storeScript store;
    PlayerController player;
    TextMeshProUGUI moleText;
    GameObject[] slots;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        moleText = store.moleText;
    }

    // Update is called once per frame
    public void toolUpgradeAction()
    {
        
        if(store.currentTool < store.toolUpgrades.Count)
        {
            store.removeItems(store.toolUpgrades[store.currentTool]);
            player.diggingRange += store.toolUpgrades[store.currentTool].rangeIncrease;
            player.upgradeClaws();
            hideRecipe();
            showRecipe();
            store.clearText();
            store.buyItem();
        }
        store.currentTool++;
    }
    
    public void showRecipe()
    {
        
        if (store.currentTool < store.toolUpgrades.Count)
        {
            StartCoroutine(talkingMole(store.toolUpgrades[store.currentTool].moleComment));
            slots = new GameObject[store.inventoryUpgrade[store.currentInventory].recipe.Length];
            for (int i = 0; i < store.toolUpgrades[store.currentTool].recipe.Length; i++)
            {
                print(store.toolUpgrades[store.currentTool].recipe.Length);
                GameObject slot = Instantiate(store.recipeIngredient, store.recipeHolder.transform);
                string text = store.getAmount(store.toolUpgrades[store.currentTool].recipe[i]);
                slots[i] = slot;
                slot.GetComponent<recipeHolder>().setText(text);
                slot.GetComponent<recipeHolder>().setImage(store.toolUpgrades[store.currentTool].recipe[i].icon);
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
        for (int i = 0; i < slots.Length; i++)
        {
            if(slots[i] != null)
            {
                Destroy(slots[i]);
            }
        }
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
