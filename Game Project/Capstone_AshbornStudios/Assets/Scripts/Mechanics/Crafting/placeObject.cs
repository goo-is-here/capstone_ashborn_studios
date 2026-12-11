using UnityEngine;
using System.Collections;
public class placeObject : MonoBehaviour
{
    [SerializeField] characterInventory invent;
    public GameObject furniture;
    [SerializeField] float refreshRate;
    [SerializeField] LayerMask groundMask;
    [SerializeField] float rotateAmount;
    bool refreshed = false;
    public bool placeItem;
    int rotate = 0;
    furnitureManager furnitureManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject managerObject = GameObject.FindGameObjectWithTag("FurnitureManager");

        if (managerObject == null)
        {
            Debug.Log("FurnitureManager not found. Furniture placement disabled in this scene.");
            enabled = false;
            return;
        }

        furnitureManager = managerObject.GetComponent<furnitureManager>();

        if (invent == null)
        {
            invent = FindFirstObjectByType<characterInventory>();
        }

        if (invent == null)
        {
            Debug.LogError("CharacterInventory not found!");
            enabled = false;
            return;
        }

        StartCoroutine(moveObject());
    }

    // Update is called once per frame
    void Update()
    {
        if (invent == null || furnitureManager == null || furniture == null)
            return;

        if (invent.selectedSlotNum >= 0 && invent.selectedSlotNum < invent.hotBarSlots && invent.furnitureToDestroy != null)
        {
            if (!refreshed && furniture != null && !furniture.GetComponent<collisionChecker>().placed && placeItem)
            {
                StartCoroutine(moveObject());
            }
            if (Input.GetKeyDown(KeyCode.R) && !furniture.GetComponent<collisionChecker>().placed)
            {
                Vector3 rotationToObject = new Vector3(0, 0, rotateAmount);
                furniture.transform.Rotate(rotationToObject);
                rotate++;
                if(rotate > 3)
                {
                    rotate = 0;
                }
                furnitureManager.receiveRotate(rotate);
            }
        }
    }
    IEnumerator moveObject()
    {
        if (furniture == null)
            yield break;

        refreshed = true;

        RaycastHit hit;

        if (Physics.Raycast(Camera.main.transform.position,
            Camera.main.transform.TransformDirection(Vector3.forward),
            out hit, Mathf.Infinity, groundMask))
        {
            furniture.transform.position = hit.point;
        }

        yield return new WaitForSeconds(refreshRate);

        refreshed = false;
    }
}
