using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
public class lanternUpgrade : MonoBehaviour
{
    [SerializeField] storeScript store;
    TextMeshProUGUI moleText;
    public PlayerController cont;
    public Lantern lantern;
    [Header("Lantern Preview")]
    [SerializeField] Image nextLanternImage;
    [SerializeField] Sprite[] lanternTierSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (store != null)
        {
            moleText = store.moleText;
            updateLanternPreview();
        }
    }

    public void updateLanternPreview()
    {
        if (nextLanternImage == null || store == null)
            return;

        if (store.currentLantern + 1 < lanternTierSprites.Length)
        {
            nextLanternImage.sprite = lanternTierSprites[store.currentLantern + 1];
            nextLanternImage.gameObject.SetActive(true);
        }
        else
        {
            nextLanternImage.gameObject.SetActive(false);
        }
    }
    public void lanternUnlockAction()
    {

        if (store.currentLantern < store.lanternUpgrade.Count &&
         store.validateInventory(store.lanternUpgrade[store.currentLantern]))
        {
            store.removeItems(store.lanternUpgrade[store.currentLantern]);

            cont.EquipLantern();
            lantern.upgradeLantern();

            hideRecipe();

            store.currentLantern++;

            updateLanternPreview();

            store.clearText();
            store.buyItem();

            showRecipe();
        }
        else
        {
            store.invalidAction();
        }
    }
    GameObject[] slots;
    public void showRecipe()
    {
        hideRecipe();

        if (store.currentLantern < store.lanternUpgrade.Count)
        {
            StartCoroutine(talkingMole(store.lanternUpgrade[store.currentLantern].moleComment));
            slots = new GameObject[store.lanternUpgrade[store.currentLantern].recipe.Length];
            for (int i = 0; i < store.lanternUpgrade[store.currentLantern].recipe.Length; i++)
            {
                GameObject slot = Instantiate(store.recipeIngredient, store.recipeHolder.transform);
                slots[i] = slot;
                string text = store.getAmount(store.lanternUpgrade[store.currentLantern].recipe[i]);
                slot.GetComponent<recipeHolder>().setText(text);
                slot.GetComponent<recipeHolder>().setImage(store.lanternUpgrade[store.currentLantern].recipe[i].icon);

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

