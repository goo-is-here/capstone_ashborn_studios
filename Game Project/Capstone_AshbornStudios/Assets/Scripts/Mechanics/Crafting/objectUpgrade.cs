using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
public class objectUpgrade : MonoBehaviour
{
    [SerializeField] storeScript store;
    TextMeshProUGUI moleText;
    [Header("Furniture Preview")]
    [SerializeField] Image nextObjectImage;
    [SerializeField] Sprite[] furnitureSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moleText = store.moleText;
        updateObjectPreview();
    }

    public void updateObjectPreview()
    {
        if (nextObjectImage == null || store == null)
            return;

        if (store.currentObject < furnitureSprites.Length &&
            store.currentObject < store.objectsToUnlock.Count)
        {
            nextObjectImage.sprite = furnitureSprites[store.currentObject];
            nextObjectImage.gameObject.SetActive(true);
        }
        else
        {
            nextObjectImage.gameObject.SetActive(false);
        }
    }
    public void objectUnlockAction()
    {

        if (store.currentObject < store.objectsToUnlock.Count)
        {
            store.removeItems(store.objectsToUnlockRecipe[store.currentObject]);

            store.addItem();

            hideRecipe();

            store.currentObject++;

            updateObjectPreview();

            store.clearText();
            store.buyItem();

            showRecipe();
        }
    }
    GameObject[] slots;
    public void showRecipe()
    {
        hideRecipe();

        if (store.currentObject < store.objectsToUnlock.Count)
        {
            StartCoroutine(talkingMole(store.objectsToUnlockRecipe[store.currentObject].moleComment));
            slots = new GameObject[store.objectsToUnlockRecipe[store.currentObject].recipe.Length];
            for (int i = 0; i < store.objectsToUnlockRecipe[store.currentObject].recipe.Length; i++)
            {
                GameObject slot = Instantiate(store.recipeIngredient, store.recipeHolder.transform);
                slots[i] = slot;
                string text = store.getAmount(store.objectsToUnlockRecipe[store.currentObject].recipe[i]);
                slot.GetComponent<recipeHolder>().setText(text);
                slot.GetComponent<recipeHolder>().setImage(store.objectsToUnlockRecipe[store.currentObject].recipe[i].icon);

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
