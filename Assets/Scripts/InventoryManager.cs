using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    List<InventoryItem> inventory = new List<InventoryItem>();

    void Start()
    {
        inventory.Add(new InventoryItem("mp3 player", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("door", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("bookmark", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("key chain", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("flowers", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("sand paper", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("window", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("pen", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("scotch tape", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("hair tie", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("deoderant", GetRandomUniqueID(), Random.Range(1, 1000)));
        inventory.Add(new InventoryItem("mouse pad", GetRandomUniqueID(), Random.Range(1, 1000)));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PrintInventory();
        }
    }

    // Creates a unique ID based on existing inventory items
    private int GetRandomUniqueID()
    {
        int uniqueID = Random.Range(1, 1000);
        foreach (InventoryItem item in inventory)
        {
            if (item.GetID() == uniqueID)
            {
                uniqueID = GetRandomUniqueID();
            }
        }
        return uniqueID;
    }

    // Prints the inventory to the console
    private void PrintInventory()
    {
        foreach (InventoryItem item in inventory)
        {
            Debug.Log("Item Name: " + item.GetItemName() + " | ID: " + item.GetID() + " | Value: " + item.GetValue());
        }
    }

    //
    private bool LinearSearchByName()
    {
        return false;
    }

    //
    private bool BinarySearchByID()
    {
        return false;
    }

    //
    private void QuickSortByValue()
    {

    }
}
