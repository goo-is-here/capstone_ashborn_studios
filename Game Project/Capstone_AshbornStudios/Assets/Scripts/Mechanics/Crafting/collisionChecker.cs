using UnityEngine;

public class collisionChecker : MonoBehaviour
{
    characterInventory invent;
    [SerializeField] MeshCollider col;
    [SerializeField] MeshRenderer rend;
    [SerializeField] Material placingMaterial;
    [SerializeField] Material collisionMaterial;
    public Material standardMaterial;
    bool canPlace = true;
    public bool placed = false;
    furnitureManager furnitureManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        invent = GameObject.FindGameObjectWithTag("Inventory").GetComponent<characterInventory>();
        furnitureManager = GameObject.FindGameObjectWithTag("FurnitureManager").GetComponent<furnitureManager>();
        if (!placed)
        {

            rend.material = placingMaterial;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (placed)
            return;

        // Cancel furniture placement
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Destroy(gameObject);
            return;
        }

        // Confirm furniture placement
        if (canPlace && Input.GetKeyDown(KeyCode.Return))
        {
            placed = true;

            rend.material = standardMaterial;
            col.isTrigger = false;

            furnitureManager.receivePosition(transform.position);

            invent.furnitureToDestroy = null;
            invent.removeCurrentFurniture();
        }
    }
    public void managerPlace()
    {
        placed = true;

        rend.material = standardMaterial;
        col.isTrigger = false;

    }
    private void OnTriggerExit(Collider other)
    {
        if (!placed)
        {
            rend.material = placingMaterial;
            canPlace = true;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!placed)
        {
            rend.material = collisionMaterial;
            canPlace = false;
        }
        
    }
}
