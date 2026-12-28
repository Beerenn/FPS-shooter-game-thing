using System.Collections.Generic;
using UnityEngine;
using static PlayerInventory;

public class InventoryObject : MonoBehaviour
{
    public List<Slot> items = new List<Slot>();
    [SerializeField] private Transform displaysHolder;
    [SerializeField] private Transform invenPlacement;
    private InventoryDisplay invenDisplay;

    public List<InventoryDisplaySlotScript> displaySlots;
    private bool isOpen;

    void Start()
    {
        invenDisplay = FindAnyObjectByType<InventoryDisplay>();

        GetDisplayItems();
        PopulateInventorySlots();
    }

    private void GetDisplayItems()
    {
        foreach (Transform child in displaysHolder)
        {
            InventoryDisplaySlotScript displaySlot = child.GetComponent<InventoryDisplaySlotScript>();
        
            displaySlots.Add(displaySlot);
        }
    }
    private void PopulateInventorySlots()
    {
        foreach (InventoryDisplaySlotScript displaySlot in displaySlots)
        {
            if (displaySlot.slotType == InventoryDisplaySlotScript.SlotType.bag)
            {
                Slot newSlot = new Slot
                {
                    containedItemType = displaySlot.type,
                    itemContained = null
                };
                items.Add(newSlot);
            }
        }
    }
    void SetInventoryLayer(bool value)
    {
        foreach (InventoryDisplaySlotScript displaySlot in displaySlots)
        {
            if (displaySlot.displayObject == null) {continue;}
            if (value)
            {
                displaySlot.displayObject.layer = 7;   
            }
            else
            {
                displaySlot.displayObject.layer = 0;
            }
        }
    }
    void Update()
    {
        if (!invenDisplay.spawned && isOpen)
        {
            Close();
        }
    }

    public void Open()
    {
        isOpen = true;
        SetInventoryLayer(true);
        invenDisplay.OpenInventory(true, invenPlacement);
    }
    public void Close()
    {
        SetInventoryLayer(false);
        isOpen = false;
    }
}
