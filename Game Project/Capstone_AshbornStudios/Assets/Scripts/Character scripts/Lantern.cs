using JetBrains.Annotations;
using System.Collections;
using System.Xml;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.MaterialProperty;

public class Lantern : MonoBehaviour, IDataPersistence
{
    private GameObject[] gems;
    private GameObject closestGem;
    public Material lanternMat;
    public float defaultDetectionDistance = 50f;
    public float detectionDistanceModifier = 1f;
    public GameObject player;

    public float defaultBrightness = 0.5f;

    public float minBrightness = 5f;
    public float maxBrightness = 20f;
    public Light pLight;
    private float brightnessRange;
    public bool lanternUnlocked = false;
    private bool gemsArrayInitialized = false;

    public MeshRenderer lanternMesh;
    public float upgradeAmount = 10f;

    bool alreadyDisplayedText = false;
    bool canDisplayText = true;
    public TextMeshProUGUI notificationText;

    [SerializeField] private float speed = 2f;

    private int tweenId = -1;

    public void SaveData(ref GameData data)
    {
        data.distanceModifier = detectionDistanceModifier;
    }

    public void LoadData(GameData data)
    {
        
        detectionDistanceModifier = data.distanceModifier;
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lanternMesh = GetComponent<MeshRenderer>();

        pLight = GetComponent<Light>();
        StartCoroutine(DelayedStart());
        brightnessRange = maxBrightness - minBrightness;
        if (lanternUnlocked)
        {
            pLight.enabled = true;
            lanternMesh.enabled = true;
        }
        else
        {
            pLight.enabled = false;
            lanternMesh.enabled = false;
        }
    }

    private IEnumerator DelayedStart()
    {
        yield return null;
        yield return null;
        yield return null;
        gems = GameObject.FindGameObjectsWithTag("Gems");
        gemsArrayInitialized = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!lanternUnlocked)
        {
            return;
        }

        if (!gemsArrayInitialized)
        {
            return;

        }

        if (gems.Length == 0)
        {
            return;
        }

        float alpha = Mathf.PingPong(Time.time * speed, 1f);

        Color c = notificationText.color;
        c.a = alpha;
        notificationText.color = c;

        closestGem = gems[0];
        foreach(GameObject gem in gems)
        {
            int index = 0;
            if (Vector3.Distance(transform.position, gem.transform.position) < Vector3.Distance(transform.position, closestGem.transform.position) || closestGem.GetComponent<gem>().collected == true)
            {
                closestGem = gem;
            }
            index += 1;
        }
        
        if(closestGem.GetComponent<gem>().collected != true)
        {

            float distanceFromGem = Vector3.Distance(transform.position, closestGem.transform.position);
            if (distanceFromGem < defaultDetectionDistance * detectionDistanceModifier)
            {
                if (canDisplayText && !alreadyDisplayedText)
                {
                    alreadyDisplayedText = true;
                    StartCoroutine(DisplayPopup());
                }
            }
            else
            {
                alreadyDisplayedText = false;
            }
            float newMult = 0f;

            newMult = (distanceFromGem / -detectionDistanceModifier) + defaultDetectionDistance;
            newMult = Mathf.Clamp(newMult, 0, defaultDetectionDistance);
            float finalValue = (newMult / defaultDetectionDistance);

            float directionalModifier = CalculateDirectionModifier(player.transform.forward, closestGem.transform.position - player.transform.position);
            //lanternMat.SetFloat("_Mult", (finalValue * directionalModifier) + defaultBrightness);
            lanternMat.SetFloat("_Step", (finalValue * directionalModifier));
            pLight.intensity = (finalValue * brightnessRange) + minBrightness;
        }
        else
        {
            lanternMat.SetFloat("_Mult", defaultBrightness);
        }


    }
    public void upgradeLantern()
    {
        if (!lanternUnlocked)
        {
            lanternUnlocked = true;
            lanternMesh.enabled = true;
            pLight.enabled = true;

        }
        else
        {
            detectionDistanceModifier += upgradeAmount;
        }
    }

    public float CalculateDirectionModifier(Vector3 DirectionToTarget, Vector3 forward)
    {
        float dot = Vector3.Dot(forward.normalized, DirectionToTarget.normalized);
        float finalModifier = (dot + 1.0f) * 0.5f;
        return finalModifier;

    }

    IEnumerator DisplayPopup()
    {
        notificationText.gameObject.SetActive(true);
        yield return new WaitForSeconds(5.0f);

        notificationText.gameObject.SetActive(false);

        yield return new WaitForSeconds(5.0f);
        canDisplayText = true;
    }
}
