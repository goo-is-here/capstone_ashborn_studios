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
    [Header("Tool Preview")]
    [SerializeField] Image nextToolImage;
    [SerializeField] Sprite[] toolTierSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        moleText = store.moleText;

        updateToolPreview();
    }

    public void updateToolPreview()
    {
        if (nextToolImage == null || store == null)
            return;

        if (store.currentTool + 1 < toolTierSprites.Length)
        {
            nextToolImage.sprite = toolTierSprites[store.currentTool + 1];
            nextToolImage.gameObject.SetActive(true);
        }
        else
        {
            nextToolImage.gameObject.SetActive(false);
        }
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

            store.currentTool++;

            updateToolPreview(); // Refresh tool image immediately

            store.clearText();
            store.buyItem();

            showRecipe();


        }
        
    }
    
    public void showRecipe()
    {

        hideRecipe();

        updateToolPreview();

        if (store.currentTool < store.toolUpgrades.Count)
        {
            StartCoroutine(talkingMole(store.toolUpgrades[store.currentTool].moleComment));
            slots = new GameObject[store.toolUpgrades[store.currentTool].recipe.Length];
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
