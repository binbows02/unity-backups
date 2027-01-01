using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class InteractionPressed : MonoBehaviour
{
    public UnityEvent onInteract;
    public TextMeshProUGUI showText;
    public string interactionText;

    private InputSystem_Actions controls;
    private bool withinArea = false;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();

        if (withinArea)
        {
            withinArea = false;
            showText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!withinArea) return;

        showText.text = interactionText;

        if (controls.Player.Interact.triggered)
        {
            onInteract.Invoke();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            showText.gameObject.SetActive(true);
            showText.text = interactionText;
            withinArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            showText.gameObject.SetActive(false);
            withinArea = false;
        }
    }
}
