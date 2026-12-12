using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
public class  changeScene : MonoBehaviour
{
    public float dist = 2f;
    public int index = 1;
    GameObject player;
    ChunkGeneration generator;
    DirtGeneration dirt;
    public DataPersistenceManager manager;
    int xThis;
    int yThis;
    int zThis;
    public string interactionText;
    public TextMeshProUGUI interactionTextBox;
    GameObject loading;
    bool alreadyDisabled = false;

    private void Start()
    {
        loading = GameObject.FindGameObjectWithTag("Loading");
        if (loading != null)
        {
            loading.SetActive(false);
        }
        player = GameObject.FindGameObjectWithTag("Player");
        GameObject temp = GameObject.FindGameObjectWithTag("DirtGen");
        if(temp != null)
        {
            generator = temp.GetComponent<ChunkGeneration>();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(player.transform.position, transform.position) < dist)
        {
            interactionTextBox.text = interactionText;
            interactionTextBox.enabled = true;
            alreadyDisabled = false;
        }
        else if (!alreadyDisabled)
        {
            alreadyDisabled = true;
            interactionTextBox.enabled = false;
        }
        if (Vector3.Distance(player.transform.position, transform.position) < dist && Input.GetKeyDown(KeyCode.E))
        {
            if (SceneManager.GetActiveScene().buildIndex == 1)
            {
                player.GetComponent<PlayerController>().posHub = player.GetComponent<PlayerController>().desperation.transform.localPosition;
            }
            else if (SceneManager.GetActiveScene().buildIndex == 2)
            {
                player.GetComponent<PlayerController>().posMine = player.GetComponent<PlayerController>().desperation.transform.localPosition;
               
            }
            StartCoroutine(waitLoad());
        }
    }
    public void saveScene(ref GameData data)
    {
        print("saving");
        chunkData newData = new chunkData(dirt.chunkBreak, xThis, yThis, zThis);

        data.chunkArray.Add(newData);
    }
    IEnumerator waitLoad()
    {
        if(loading != null)
        {
            loading.SetActive(true);
        }
        DataPersistenceManager.instance.SaveGame();
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(index);
    }
}
