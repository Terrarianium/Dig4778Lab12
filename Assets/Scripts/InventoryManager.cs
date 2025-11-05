using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    List<InventoryItem> inventory = new List<InventoryItem>();

    private int[] valueArray = new int[100];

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
        if (Input.GetKeyDown(KeyCode.V))
        {
            QuickSortByValue(0, inventory.Count - 1);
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
    private void QuickSortByValue(int first, int last)
    {
        if (first < last)
        {
            int pivot = Partition(first, last);

            QuickSortByValue(first, pivot - 1);
            QuickSortByValue(pivot + 1, last);

        }
    }




    public int Partition(int first, int last)
    {
        int pivot = inventory[last].GetValue();
        int smaller = first - 1;

        for (int element = first; element < last; element++)
        {
            if (inventory[element].GetValue() < pivot)
            {
                smaller++;

                InventoryItem temporary = inventory[smaller];
                inventory[smaller] = inventory[element];
                inventory[element] = temporary;

            }
        }

        InventoryItem temporaryNext = inventory[smaller + 1];
        inventory[smaller + 1] = inventory[last];
        inventory[last] = temporaryNext;

        return smaller + 1;

    }
}
