using UnityEngine;
using System.Collections;

public class pickUpItem : MonoBehaviour
{
    public string itemName;
    public string description;
    public Sprite icon;
    public int count = 1;
    public ItemEnum enu;
    public BlockObject worldPrefab;

    bool collected = false;
    bool canBeCollected = true;

    GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void StartPickupCooldown(float delay)
    {
        canBeCollected = false;
        StartCoroutine(PickupCooldown(delay));
    }

    IEnumerator PickupCooldown(float delay)
    {
        yield return new WaitForSeconds(delay);
        canBeCollected = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") &&
            !collected && canBeCollected)
        {
            collected = true;

            Item ite = new Item(
                itemName,
                description,
                icon,
                count,
                enu,
                worldPrefab.dropped
            );

            player.gameObject.GetComponent<PlayerController>()
                .addItemInventory(ite, this);

            itemDestroy();
        }
    }

    public void itemDestroy()
    {
        Destroy(this.gameObject);
    }
}