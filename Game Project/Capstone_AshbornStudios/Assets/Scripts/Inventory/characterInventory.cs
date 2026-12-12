using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class characterInventory : MonoBehaviour, IDataPersistence
{
    public Item[] inventoryItemList;
    List<GameObject> inventorySlotArray;
    public int hotBarSlots = 6;
    public int numSlots = 12;
    [SerializeField] int numSlotsPerRow = 6;
    [SerializeField] float spawnDistance = 5f;
    [SerializeField] float throwSpeed = 2f;
    public GameObject slotPrefab;
    public GameObject hotBarSlotParent;
    public GameObject[] inventorySlotParent; 
    PlayerController player;
    public bool showingInventory = false;
    [SerializeField] int maxItem = 99;
    public int selectedSlotNum = -1;
    public List<Item> tempList = new List<Item>();
    public pickUpItem[] obj;
    public FurnitureObject[] furniture;
    [SerializeField] placeObject placeItem;
    public GameObject furnitureToDestroy = null;
    public AudioClip select;
    public AudioSource source;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryItemList = new Item[hotBarSlots + numSlots];
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        //sets intial amount for array
        inventorySlotArray = new List<GameObject>();
        //creates hotbar slots
        for(int i = 0; i < hotBarSlots; i++)
        {
            GameObject slot = Instantiate(slotPrefab, hotBarSlotParent.transform);
            inventorySlotArray.Add(slot);
        }
        if(tempList != null)
        {
            print("bitch" + tempList.Count);
            foreach (Item ite in tempList)
            {
                if(ite.enu == ItemEnum.FURNITURE)
                {
                    addFurniture(ite);
                }
                else
                {
                    addItem(ite);
                }
            }
        }
        updateSlotNumber();
        updateDisplayedInventory();

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.I)){
            if (!showingInventory)
            {
                displayInventory();
            }
            else
            {
                hideInventory();
            }
        }
        processSlot();
        placeItemCheck();
        if (Input.GetKeyDown(KeyCode.Q))
        {
            dropItem();
        }
    }
    private void placeItemCheck()
    {
        if(selectedSlotNum < hotBarSlots && selectedSlotNum >= 0 && placeItem != null && inventoryItemList[selectedSlotNum] != null && inventoryItemList[selectedSlotNum].enu == ItemEnum.FURNITURE && furnitureToDestroy == null)
        {
            placeItem.placeItem = true;
            GameObject furniture = Instantiate(inventoryItemList[selectedSlotNum].worldPrefab);
            furnitureToDestroy = furniture;
            placeItem.furniture = furniture;
        }
        else if(furnitureToDestroy != null && (selectedSlotNum > hotBarSlots || selectedSlotNum < 0 || inventoryItemList[selectedSlotNum].enu != ItemEnum.FURNITURE))
        {
            Destroy(furnitureToDestroy);
        }
    }
    public void removeCurrentFurniture()
    {
        if (selectedSlotNum >= 0 && selectedSlotNum < inventoryItemList.Length && inventoryItemList[selectedSlotNum] != null && inventoryItemList[selectedSlotNum].enu == ItemEnum.FURNITURE)
        {
            inventoryItemList[selectedSlotNum] = null;
            updateDisplayedInventory();
        }
    }
    private void processSlot()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            source.PlayOneShot(select);
            inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.SetActive(!inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.activeSelf);
            inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            if (inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.activeSelf)
            {
                selectedSlotNum = 0;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            source.PlayOneShot(select);
            inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.SetActive(!inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.activeSelf);
            inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            if (inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.activeSelf)
            {
                selectedSlotNum = 1;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            source.PlayOneShot(select);
            inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.SetActive(!inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.activeSelf);
            inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            if (inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.activeSelf)
            {
                selectedSlotNum = 2;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            source.PlayOneShot(select);
            inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.SetActive(!inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.activeSelf);
            inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            if (inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.activeSelf)
            {
                selectedSlotNum = 3;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            source.PlayOneShot(select);
            inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.SetActive(!inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.activeSelf);
            inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            if (inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.activeSelf)
            {
                selectedSlotNum = 4;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            source.PlayOneShot(select);
            inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.SetActive(!inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.activeSelf);
            inventorySlotArray[1].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[2].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[3].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[4].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            inventorySlotArray[0].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
            if (inventorySlotArray[5].GetComponent<InventorySlot>().selectedSlot.activeSelf)
            {
                selectedSlotNum = 5;
            }
        }
    }

    private void dropItem()
    {
        if (selectedSlotNum >= 0 &&
            selectedSlotNum < inventoryItemList.Length &&
            inventoryItemList[selectedSlotNum] != null &&
            inventoryItemList[selectedSlotNum].enu != ItemEnum.NULL)
        {
            print(player.gameObject);

            Vector3 pos = player.transform.TransformPoint(Vector3.forward * spawnDistance);

            GameObject drop = Instantiate(
                inventoryItemList[selectedSlotNum].worldPrefab,
                pos,
                player.transform.rotation
            );

            pickUpItem dropVariables = drop.GetComponent<pickUpItem>();

            dropVariables.count = inventoryItemList[selectedSlotNum].count;

            // Prevent immediate pickup for 1 second
            dropVariables.StartPickupCooldown(1f);

            inventoryItemList[selectedSlotNum] = null;
            updateDisplayedInventory();
        }
    }

    private void displayInventory()
    {
        player.canMove = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        showingInventory = true;
        int slotNumber = 6;
        int rows = Mathf.CeilToInt((float)numSlots / (float)numSlotsPerRow);
        for(int j = 0; j < rows; j++)
        {
            for(int i = 0; i < numSlotsPerRow; i++)
            {
                if(slotNumber < numSlots)
                {
                    GameObject slot = Instantiate(slotPrefab, inventorySlotParent[j].transform);
                    inventorySlotArray.Add(slot);
                    slotNumber++;
                }
            }
        }
        updateSlotNumber();
        updateDisplayedInventory();
    }

    private void hideInventory()
    {
        player.canMove = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        showingInventory = false;
        for (int i = hotBarSlots; i < inventorySlotArray.Count; i++)
        {
            Destroy(inventorySlotArray[i].gameObject);
        }
        inventorySlotArray.RemoveRange(hotBarSlots, numSlots-hotBarSlots);
    }

    //to be rewritten and condensed
    public void addItem(Item ite, pickUpItem obj = null)
    {
        if (countInventory() == 0)
        {
            if (ite.count > maxItem)
            {
                int overFlow = ite.count - maxItem;
                ite.count = maxItem;
                inventoryItemList[0] = ite;
                Item itemTemp = new Item(ite.itemName, ite.description, ite.icon, overFlow, ite.enu, ite.worldPrefab);
                addItem(itemTemp, obj);
            }
            else
            {
                inventoryItemList[0] = ite;
                if(obj != null)
                {
                    obj.itemDestroy();
                }
            }
            
        }
        else
        {
            bool added = false;
            int indexList = 0;
            while(!added && indexList < inventoryItemList.Length)
            {
                if (inventoryItemList[indexList] == null || inventoryItemList[indexList].enu == ItemEnum.NULL)
                {
                    if (ite.count > maxItem)
                    {
                        int overFlow = ite.count - maxItem;
                        ite.count = maxItem;
                        inventoryItemList[indexList] = ite;
                        Item itemTemp = new Item(ite.itemName, ite.description, ite.icon, overFlow, ite.enu, ite.worldPrefab);
                        addItem(itemTemp, obj);
                    }
                    else
                    {
                        inventoryItemList[indexList] = ite;
                        if (obj != null)
                        {
                            obj.itemDestroy();
                        }
                    }
                    added = true;
                    
                }
                else if (inventoryItemList[indexList].enu == ite.enu && inventoryItemList[indexList].count < maxItem)
                {
                    int newCount = inventoryItemList[indexList].count + ite.count;
                    if (newCount <= maxItem)
                    {
                        inventoryItemList[indexList].count = newCount;
                        if (obj != null)
                        {
                            obj.itemDestroy();
                        }
                    }
                    else
                    {
                        int overFlow = newCount - maxItem;
                        inventoryItemList[indexList].count = maxItem;
                        Item itemTemp = new Item(ite.itemName, ite.description, ite.icon, overFlow, ite.enu, ite.worldPrefab);
                        addItem(itemTemp, obj);
                    }
                    added = true;
                    
                }
                
                indexList++;
            }
        }
        updateDisplayedInventory();
    }
    public void removeItem(ItemEnum ite, int amount)
    {
        if (amount <= 0)
            return;
        int totalCount = 0;
        for (int i = 0; i < inventoryItemList.Length; i++)
        {
            if (inventoryItemList[i] != null && inventoryItemList[i].enu == ite)
            {
                totalCount += inventoryItemList[i].count;
            }
        }
        if (totalCount < amount)
            return;
        for (int i = 0; i < inventoryItemList.Length && amount > 0; i++)
        {
            Item item = inventoryItemList[i];

            if (item == null || item.enu != ite)
                continue;
            print("here 3");
            if (item.count <= amount)
            {
                print("bleh");
                amount -= item.count;
                inventoryItemList[i] = null;
            }
            else
            {
                print("bleh2");
                item.count -= amount;
                amount = 0;
            }
        }

        updateDisplayedInventory();
    }
    private int countInventory()
    {
        int capacity = 0;
        for(int i = 0; i < inventoryItemList.Length; i++)
        {
            if(inventoryItemList[i] != null && inventoryItemList[i].enu != ItemEnum.NULL)
            {
                capacity++;
            }
        }
        return capacity;
    }
    private void updateDisplayedInventory()
    {
        for(int i = 0; i < inventorySlotArray.Count; i++)
        {
            if(inventoryItemList[i] == null || inventoryItemList[i].enu == ItemEnum.NULL)
            {
                inventorySlotArray[i].GetComponent<InventorySlot>().emptySlot();
            }
            else
            {
                inventorySlotArray[i].GetComponent<InventorySlot>().setSlot(inventoryItemList[i]);
            }
        }
    }
    private void updateSlotNumber()
    {
        for(int i = 0; i < inventorySlotArray.Count; i++)
        {
            inventorySlotArray[i].GetComponent<InventorySlot>().slotIndex = i;
        }
    }
    public void swapItems(int targetSlot)
    {
        Item tempItem = inventoryItemList[targetSlot];
        inventoryItemList[targetSlot] = inventoryItemList[selectedSlotNum];
        inventoryItemList[selectedSlotNum] = tempItem;
        inventorySlotArray[selectedSlotNum].GetComponent<InventorySlot>().selectedSlot.SetActive(false);
        selectedSlotNum = -1;
        updateDisplayedInventory();
    }
    //Load data. Read variables from game data into variables here
    public void LoadData(GameData data)
    {
        numSlots = data.numSlots;
        //StartCoroutine(DelayedLoadData(data));
        foreach (Item ite in data.inventory)
        {
            for (int i = 0; i < obj.Length; i++)
            {
                if (obj[i] != null &&  ite != null && obj[i].enu == ite.enu)
                {
                    Item newIte = new Item(ite.itemName, ite.description, obj[i].icon, ite.count, ite.enu, obj[i].worldPrefab.dropped);
                    tempList.Add(newIte);
                }
            }
            for (int i = 0; i < furniture.Length; i++)
            {
                if (ite.enu == ItemEnum.FURNITURE)
                {
                    if (ite.itemName == furniture[i].itemName)
                    {
                        Item newFurniture = new Item(ite.itemName, ite.description, furniture[i].icon, 1, ItemEnum.FURNITURE, furniture[i].worldPrefab);
                        tempList.Add(newFurniture);
                    }
                }
            }
        }
    }

    private IEnumerator DelayedLoadData(GameData data)
    {
        yield return null;
        yield return null;
        yield return null;

        foreach (Item ite in data.inventory)
        {
            for (int i = 0; i < obj.Length; i++)
            {
                if (obj[i].enu == ite.enu)
                {
                    Item newIte = new Item(ite.itemName, ite.description, obj[i].icon, ite.count, ite.enu, obj[i].worldPrefab.dropped);
                    tempList.Add(newIte);
                }
            }
            for (int i = 0; i < furniture.Length; i++)
            {
                if (ite.enu == ItemEnum.FURNITURE)
                {
                    if (ite.itemName == furniture[i].itemName)
                    {
                        Item newFurniture = new Item(ite.itemName, ite.description, furniture[i].icon, 1, ItemEnum.FURNITURE, furniture[i].worldPrefab);
                        tempList.Add(newFurniture);
                    }
                }
            }
        }
    }

    public void addFurniture(Item ite)
    {
        print("called");
        bool added = false;
        for(int i = 0; i < inventoryItemList.Length; i++)
        {
            if(inventoryItemList[i] == null && !added)
            {
                inventoryItemList[i] = ite;
                added = true;
            }
        }
    }
    //save variables into game data
    public void SaveData(ref GameData data)
    {
        data.numSlots = numSlots;
        if (data != null)
        {
            data.inventory.Clear();
            foreach(Item ite in inventoryItemList)
            {
                data.inventory.Add(ite);
            }
        }

    }

    public void increaseStackSizeAmount(int increaseAmount)
    {
        maxItem += increaseAmount;
    }

    public void increaseNumInventorySlots(int increaseAmount)
    {
        numSlots += increaseAmount;
    }
}
