using UnityEngine;
using TMPro;
public class tutorialScript : MonoBehaviour
{
    [TextArea]
    [SerializeField] GameObject[] tutorialInformation;
    [SerializeField] TextMeshProUGUI text;
    public int stringToDisplay;
    [SerializeField] GameObject leftArrow;
    [SerializeField] GameObject rightArrow;

    // Update is called once per frame
    void Update()
    {
        stringToDisplay = Mathf.Clamp(stringToDisplay, 0, tutorialInformation.Length-1);
        if(stringToDisplay == 0)
        {
            leftArrow.SetActive(false);
        }
        else
        {
            leftArrow.SetActive(true);
        }
        if(stringToDisplay >= tutorialInformation.Length-1)
        {
            rightArrow.SetActive(false);
        }
        else
        {
            rightArrow.SetActive(true);
        }
        for (int i = 0; i < tutorialInformation.Length; i++)
        {
            if(i == stringToDisplay)
            {
                tutorialInformation[stringToDisplay].SetActive(true);
            }
            else
            {
                tutorialInformation[stringToDisplay].SetActive(false);
            }
        }
        
    }
}
