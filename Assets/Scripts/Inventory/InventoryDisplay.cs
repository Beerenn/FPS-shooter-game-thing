using System.Collections.Generic;
using UnityEngine;

public class InventoryDisplay : MonoBehaviour
{
    public List<InventoryDisplaySlotScript> displaySlots = new List<InventoryDisplaySlotScript>();

    private PlayerInventory inventory;

    [SerializeField] private Transform whereToSpawn;
    [SerializeField] private Camera inventoryCam;
    private CameraManager cameraManager;

    [SerializeField] private Transform displaySlotHolder;
    public bool spawned = false;
    private float despawnDistance = 10f;

    void Start()
    {
        cameraManager = FindAnyObjectByType<CameraManager>();

        inventory = FindAnyObjectByType<PlayerInventory>();

        foreach (Transform child in displaySlotHolder)
        {
            displaySlots.Add(child.GetComponent<InventoryDisplaySlotScript>());
        }
    }

    public void ResetInventoryDisplay()
    {
        foreach (InventoryDisplaySlotScript displaySlot in displaySlots)
        {
            if (displaySlot.displayedItem != null)
            {
                displaySlot.DestroyDisplayed();
            }
            displaySlot.displayedItem = null;
        }
    }

    public void OpenInventory(bool withObject = false, Transform whereToPlace = null)
    {
        Transform targetTp;

        if (withObject && whereToPlace != null)
        {
            targetTp = whereToPlace;
        }
        else
        {
            targetTp = whereToSpawn;
        }

        transform.position = targetTp.position;
        transform.rotation = targetTp.rotation;

        spawned = true;

        inventoryCam.enabled = true;
    }

    public void CloseInventory()
    {
        inventory.PopulateInventory();
        inventory.PopulateHotbar();

        spawned = false;
        inventoryCam.enabled = false;
    }

    void Update()
    {
        if (spawned && Vector3.Distance(cameraManager.transform.position, transform.position) > despawnDistance)
        {
            CloseInventory();
        }
    }
}
