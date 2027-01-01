using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItem : MonoBehaviour
{
    public ItemData item;

    private Inventory inventoryScript;

    public void Start()
    {
        inventoryScript = GameObject.Find("Player").GetComponent<Inventory>();
    }

    public void PickedupItem()
    {
        inventoryScript.items.Add(item);
        Destroy(gameObject);
    }

}
