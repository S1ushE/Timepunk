
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class HandItemSwitcher : MonoBehaviour
{
    [Header("Items")]
    public GameObject[] items;

    [Header("Scroll Settings")]
    [Tooltip("Time in seconds between item switches")]
    public float scrollDelay = 0.3f;

    private int selectedItem = 0;
    private float nextScrollTime = 0f;

    void Start()
    {
        if (items == null || items.Length == 0)
        {
            Debug.LogError("No items assigned!");
            return;
        }

        SelectItem();
    }

    void Update()
    {
        if (Time.time < nextScrollTime)
            return;

        float scroll = 0f;

        #if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            scroll = Mouse.current.scroll.ReadValue().y;
        }
        #elif ENABLE_LEGACY_INPUT_MANAGER
        scroll = Input.GetAxis("Mouse ScrollWheel");
        #endif

        if (scroll > 0f)
        {
            selectedItem++;

            if (selectedItem >= items.Length)
                selectedItem = 0;

            SelectItem();
            nextScrollTime = Time.time + scrollDelay;
        }
        else if (scroll < 0f)
        {
            selectedItem--;

            if (selectedItem < 0)
                selectedItem = items.Length - 1;

            SelectItem();
            nextScrollTime = Time.time + scrollDelay;
        }
    }

    void SelectItem()
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null)
                items[i].SetActive(i == selectedItem);
        }

        Debug.Log("Currently selected: " + selectedItem);
    }
}
