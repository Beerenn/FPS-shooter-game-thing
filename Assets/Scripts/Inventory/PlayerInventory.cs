using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization.Formatters;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public Item.ItemType containedItemType;
        public Item itemContained;
        public InventoryDisplaySlotScript displaySlot;
    }

    public List<Slot> inventoryItems = new List<Slot>();
    public List<Slot> hotbar;

    [SerializeField] private Transform equipParent;

    private Slot selectedSlotHotbar;
    private InventoryDisplaySlotScript hoveredDisplaySlot;
    private InventoryDisplaySlotScript selectedDisplaySlot;

    // Input Management
    private PlayerInput input;
    private InputAction slot1Action;
    private InputAction slot2Action;
    private InputAction slot3Action;
    private InputAction slot4Action;
    private InputAction inventoryAction;
    private InputAction equipOrUseAction;
    private InputAction inventorySelectAction;


    [SerializeField] private Transform invenCam;
    [SerializeField] private LayerMask whatIsInventory = 7;

    private GameObject equippedObject = null;
    private Slot headSlot = new Slot
    {
        containedItemType = Item.ItemType.armor,
        itemContained = null
    };
    private Slot torsoSlot = new Slot
    {
        containedItemType = Item.ItemType.armor,
        itemContained = null
    };
    private Slot legsSlot = new Slot
    {
        containedItemType = Item.ItemType.armor,
        itemContained = null
    };
    private Slot feetSlot = new Slot
    {
        containedItemType = Item.ItemType.armor,
        itemContained = null
    };

    private InventoryDisplay inventoryDisplay;
    
    void Start()
    {
        inventoryDisplay = FindAnyObjectByType<InventoryDisplay>();

        input = FindAnyObjectByType<PlayerInput>();
        slot1Action = input.actions["HotbarSlot1"];
        slot2Action = input.actions["HotbarSlot2"];
        slot3Action = input.actions["HotbarSlot3"];
        slot4Action = input.actions["HotbarSlot4"];
        inventoryAction = input.actions["Inventory"];
        inventorySelectAction = input.actions["Fire"];
        equipOrUseAction = input.actions["Equip/Use"];

        PopulateInventory();
        PopulateHotbar();
    }

    public void PopulateInventory()
    {
        inventoryItems = new List<Slot>();

        foreach (InventoryDisplaySlotScript displaySlot in inventoryDisplay.displaySlots)
        {
            if (displaySlot.slotType == InventoryDisplaySlotScript.SlotType.bag)
            {
                Slot newSlot = new Slot
                {
                    containedItemType = displaySlot.type,
                    itemContained = displaySlot.displayedItem,
                    displaySlot = displaySlot
                };
                inventoryItems.Add(newSlot);
            }
        }
    }
    public void PopulateHotbar()
    {
        hotbar = new List<Slot>();
        foreach (InventoryDisplaySlotScript displaySlot in inventoryDisplay.displaySlots)
        {
            if (displaySlot.slotType == InventoryDisplaySlotScript.SlotType.hotbar)
            {        
                Slot newSlot = new Slot
                {
                    containedItemType = displaySlot.type,
                    itemContained = displaySlot.displayedItem,
                    displaySlot = displaySlot
                };
                hotbar.Add(newSlot);
            }
        }
    }


    void Update()
    {
        HandleInputs();

        if (inventoryDisplay.spawned)
        {
            lookRay();
        }
    }
    private void lookRay()
    {
        RaycastHit hit;
        if(Physics.Raycast(invenCam.position, invenCam.transform.forward, out hit, 100f, whatIsInventory, QueryTriggerInteraction.Collide))
        {
            if (hit.transform.GetComponent<InventoryDisplaySlotScript>() != null)
            {
                hoveredDisplaySlot = hit.transform.GetComponent<InventoryDisplaySlotScript>();
            }
        }
    
    }

    public bool addItem(Item item)
    {
        foreach (Slot slot in inventoryItems)
        {
            if (slot.itemContained == null)
            {
                if (slot.containedItemType == item.itemType || slot.containedItemType == Item.ItemType.ANY)
                {
                    slot.itemContained = item;
                    slot.displaySlot.ChangeDisplayedItem(item);

                    return true;
                }
            }   
        }
        

        if (addToHotbar(item, doInvenCheck: false))
        {
            return true;
        }
        
        return false;
    }

    public void removeItem(Item item, int amount)
    {
        
    }

    private bool CheckInventoryContains(Item item)
    {
        foreach (Slot slot in inventoryItems)
        {
            if (slot.itemContained == item)
            {
                return true;
            }
        }

        return false;
    }
    private bool CheckHotbarContains(Item item)
    {
        foreach (Slot slot in hotbar)
        {
            if (slot.itemContained == item)
            {
                return true;
            }
        }

        return false;
    }
    public void UnequipHands()
    {
        Destroy(equippedObject);
    }

    public void EquipHands(Item item)
    {
        if (item == null)
        {
            UnequipHands();
        }
        else if (CheckHotbarContains(item))
        {
            if (item.itemType == Item.ItemType.weapon)
            {
                UnequipHands();
                equippedObject = Instantiate(item.prefab, equipParent, false);
                equippedObject.transform.position = equipParent.position;
                equippedObject.layer = 3;
            }
        }
    }

    private Item EquipArmor(Item item)
    {
        print("Equipping armor");


        Slot targetSlot;
        if (item.armorType == Item.ArmorType.head)
        {
            targetSlot = headSlot;
        }
        else if (item.armorType == Item.ArmorType.torso)
        {
            targetSlot = torsoSlot;
        }
        else if (item.armorType == Item.ArmorType.legs)
        {
            targetSlot = legsSlot;
        }
        else if (item.armorType == Item.ArmorType.feet)
        {
            targetSlot = feetSlot;
        }
        else
        {
            print("Please input a valid string to EquipArmor()");
            return item;
        }
        Item beforeItem = targetSlot.itemContained;

        targetSlot.itemContained = item;

        return beforeItem;
    }

    private int InventorySearch(Item item)
    {
        for (int i = 0; i < inventoryItems.Count; i++)
        {
            Slot slot = inventoryItems[i];
            if (slot.itemContained == item)
            {
                return i;
            }
        }

        return -1;
    }

    public bool addToHotbar(Item item, int slotNum = 0, bool doInvenCheck = true)
    {
        if (doInvenCheck && !CheckInventoryContains(item))
        {
            return false;
        }

        if (slotNum == 0)
        {
            foreach (Slot slot in hotbar)
            {
                if (slot.itemContained == null && slot.containedItemType == item.itemType)
                {
                    slot.itemContained = item;
                    slot.displaySlot.ChangeDisplayedItem(item);

                    if (doInvenCheck) {inventoryItems[InventorySearch(item)].itemContained = null;}
                    return true;
                }
            }
        }
        else if (hotbar[slotNum-1].itemContained == null && hotbar[slotNum-1].containedItemType == item.itemType)
        {
            hotbar[slotNum-1].itemContained = item;
            hotbar[slotNum-1].displaySlot.ChangeDisplayedItem(item);
                    
            if (doInvenCheck) {inventoryItems[InventorySearch(item)].itemContained = null;}
            return true;
        }
        
        return false;
    }

    private void HandleInputs()
    {
        if (slot1Action.ReadValue<float>() == 1)
        {
            SelectSlot(1);
        }
        if (slot2Action.ReadValue<float>() == 1)
        {
            SelectSlot(2);
        }
        if (slot3Action.ReadValue<float>() == 1)
        {
            SelectSlot(3);
        }
        if (slot4Action.ReadValue<float>() == 1)
        {
            SelectSlot(4);
        }
        
        if (inventoryAction.WasPressedThisFrame())
        {
            if (!inventoryDisplay.spawned)
            {
                inventoryDisplay.OpenInventory();                
            }
            else
            {
                inventoryDisplay.CloseInventory();
            }
        }

        if (inventoryDisplay.spawned)
        {
            if (inventorySelectAction.WasPerformedThisFrame())
            {
                if (hoveredDisplaySlot.displayedItem == null && selectedDisplaySlot != null)
                {
                    MoveItem(selectedDisplaySlot, hoveredDisplaySlot);
                }
                else
                {
                    selectedDisplaySlot = hoveredDisplaySlot;
                }
            }

            if (equipOrUseAction.WasPerformedThisFrame())
            {
                if (FindSlotFromDisplay(selectedDisplaySlot) != null)
                {
                    if (selectedDisplaySlot.displayedItem.itemType == Item.ItemType.armor)
                    {
                        selectedDisplaySlot.ChangeDisplayedItem(EquipArmor(selectedDisplaySlot.displayedItem));
                        selectedDisplaySlot = null;
                    }
                }
            }
        }
    }

    private void MoveItem(InventoryDisplaySlotScript fromSlot, InventoryDisplaySlotScript toSlot)
    {
        if (fromSlot.type != toSlot.type && toSlot.type != Item.ItemType.ANY){return;}
        toSlot.ChangeDisplayedItem(fromSlot.displayedItem);
        fromSlot.ChangeDisplayedItem(null);

        selectedDisplaySlot = null;
    }

    private void SelectSlot(int slotNum)
    {
        if (selectedSlotHotbar == hotbar[slotNum-1]) {return;}
        selectedSlotHotbar = hotbar[slotNum-1];
        EquipHands(hotbar[slotNum-1].itemContained);
    }

    public Slot FindSlotFromDisplay(InventoryDisplaySlotScript displaySlot)
    {
        foreach (Slot slot in inventoryItems)
        {
            if (slot.displaySlot == displaySlot)
            {
                return slot;
            }
        }

        return null;
    }

    
}
