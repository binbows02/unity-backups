using Unity.VisualScripting;
using UnityEngine;

public class DoorOpenClose : MonoBehaviour
{
    public float speed = 5f;
    public GameObject doorPrefab;
    public ItemData requiredItem;

    private string keyRequiredText;
    private bool isOpen = false;
    private Vector3 openPosition;
    private Vector3 closedPosition;
    private InteractionPressed interactionPressedScript;
    private Inventory inventoryScript;

    void Start()
    {
        if (requiredItem != null) keyRequiredText = $"({requiredItem.itemName} required)";

        inventoryScript = GameObject.Find("Player").GetComponent<Inventory>();
        interactionPressedScript = doorPrefab.GetComponent<InteractionPressed>();
        closedPosition = transform.localPosition;
        openPosition = closedPosition + new Vector3(1f, 0, 0);
    }

    void Update()
    {
        if (isOpen)
        {
            interactionPressedScript.interactionText = "[E] Close door";
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, openPosition, speed * Time.deltaTime);
        }
        else
        {
            interactionPressedScript.interactionText = $"[E] Open door \n{keyRequiredText}";
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, closedPosition, speed * Time.deltaTime);
        }
    }

    public void Toggle()
    {
        if (isOpen) isOpen = false;

        else
        {
            if (requiredItem == null
            || requiredItem && inventoryScript.items.Contains(requiredItem))
                isOpen = true;
            else Debug.Log($"missing {requiredItem.itemName}");

        }
    }
}
