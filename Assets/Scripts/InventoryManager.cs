using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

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

        Debug.Log("Inventory at start:");
        PrintInventory();

        InventoryItem wantedItem = null;
        do
        {
            int wantedItemID = Random.Range(1, 100);
            wantedItem = BinarySearchByID(wantedItemID);
            if (wantedItem != null)
            {
                Debug.Log("Found item by ID! Item Name: " + wantedItem.GetItemName() + " | ID: " + wantedItem.GetID() + " | Value: " + wantedItem.GetValue());
            }
            else
            {
                Debug.Log("Item not found at ID: " + wantedItemID + ".");
            }
        } while (wantedItem == null);

        Debug.Log("Inventory after sorting by ID:");
        PrintInventory();

        wantedItem = null;
        do
        {
            string[] possibleItems = { "mp4 player", "trapdoor", "bookmarks", "key chain", "flower", "paper", "window", "pencil", "tape", "hair", "deoderant", "mouse" };
            string wantedItemName = possibleItems[Random.Range(0, possibleItems.Length)];
            wantedItem = LinearSearchByName(wantedItemName);
            if (wantedItem != null)
            {
                Debug.Log("Found item by Name! Item Name: " + wantedItem.GetItemName() + " | ID: " + wantedItem.GetID() + " | Value: " + wantedItem.GetValue());
            }
            else
            {
                Debug.Log("Item not found with Name: " + wantedItemName + ".");
            }
        } while (wantedItem == null);

        QuickSortByValue(0, inventory.Count - 1);
        Debug.Log("Inventory after sorting by Value:");
        PrintInventory();
    }

    // Creates a unique ID based on existing inventory items
    private int GetRandomUniqueID()
    {
        int uniqueID = Random.Range(1, 100);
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

    // Searches the inventory by name using linear search. Return the item if found, null if not found.
    private InventoryItem LinearSearchByName(string lookForItem)
    {
        foreach (InventoryItem item in inventory)
        {
            if (item.GetItemName() == lookForItem)
            {
                return item;
            }
        }
        return null;
    }

    // Sorts the invenotry by ID then searches the inventory by ID using binary search.
    private InventoryItem BinarySearchByID(int lookForID)
    {
        inventory.Sort((x, y) => x.GetID().CompareTo(y.GetID()));

        int left = 0;
        int right = inventory.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (inventory[mid].GetID() == lookForID)
            {
                return inventory[mid];
            }
            else if (inventory[mid].GetID() < lookForID)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return null;
    }




















  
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
