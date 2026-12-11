using Journal;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Jounal : MonoBehaviour
{
    [Header("Journal Parameters")]
    public int numPages;
    public int numGems;

    [Header("Refrences")]
    public GameObject leftPage;
    public GameObject rightPage;
    public Image leftImage;
    public Image rightImage;
    public TextMeshProUGUI rightGemNameText;
    public TextMeshProUGUI leftGemNameText;
    public TextMeshProUGUI leftGemDescriptionText;
    public TextMeshProUGUI rightGemDescriptionText;
    public TextMeshProUGUI leftGemAbilityText;
    public TextMeshProUGUI rightGemAbilityText;
    public JournalDatabase journalDatabase;
    public Button leftButton;
    public Button rightButton;
    public PlayerController playerController;
    public Sprite[] gemThumbnails;

    public GameObject pause;
    //private variables
    public int currentPage = 0;
    [HideInInspector]
    public bool isOpen = false;
    private Canvas canvas;

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
    }

    public void OpenJournal(int pageToOpen = -1)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (pause.activeSelf) return;
        if(pageToOpen >= 0)
        {
            currentPage = pageToOpen;
        }



        canvas.enabled = true;
        isOpen = true;
        UpdateText();
        UpdateShowButtons();

    }

    public void SetPage(int gemID)
    {
        currentPage = journalDatabase.getGemNumber(gemID) / 2;
    }

    public void FlipPageLeft()
    {
        currentPage -= 1;
        UpdateText();
        UpdateShowButtons();
    }

    public void FlipPageRight()
    {
        currentPage += 1;
        UpdateText();
        UpdateShowButtons();
    }

    public void CloseJournal()
    {
        canvas.enabled = false;
        isOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UpdateText()
    {
        
        int gemIndex = (currentPage * 2) + 1;
        print(journalDatabase.getGemID(gemIndex));
        if (GemManager.collectedGems[journalDatabase.getGemID(gemIndex)])
        {
            leftPage.SetActive(true);
            leftGemNameText.text = journalDatabase.getGemName(gemIndex);
            leftGemDescriptionText.text = journalDatabase.getGemDescription(gemIndex);
            leftGemAbilityText.text = journalDatabase.getGemAbilityDescription(gemIndex);
            leftImage.sprite = gemThumbnails[gemIndex - 1];
        }
        else
        {
            leftPage.SetActive(false);
        }
        gemIndex += 1;
        if(!(gemIndex > numGems))
        {
            if (GemManager.collectedGems[journalDatabase.getGemID(gemIndex)])
            {
                rightPage.SetActive(true);
                rightGemNameText.text = journalDatabase.getGemName(gemIndex);
                rightGemDescriptionText.text = journalDatabase.getGemDescription(gemIndex);
                rightGemAbilityText.text = journalDatabase.getGemAbilityDescription(gemIndex);
                rightImage.sprite = gemThumbnails[gemIndex - 1];
            }
            else
            {
                rightPage.SetActive(false);
            }
        }
        else
        {
            rightPage.SetActive(false);
        }

    }

    public void UpdateShowButtons()
    {
        if(currentPage == 0)
        {
            leftButton.gameObject.SetActive(false);
        }
        else
        {
            leftButton.gameObject.SetActive(true);
        }

        if(currentPage >= numPages)
        {
            rightButton.gameObject.SetActive(false);
        }
        else
        {
            rightButton.gameObject.SetActive(true);
        }
    }
}
