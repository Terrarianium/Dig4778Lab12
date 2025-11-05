using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryItem
{
    private string itemName = "";
    private int ID = -1;
    private int Value = -1;

    public InventoryItem(string name, int id, int value)
    {
        itemName = name;
        ID = id;
        Value = value;
    }

    public string GetItemName()
    {
        return itemName;
    }

    public int GetID()
    {
        return ID;
    }

    public int GetValue()
    {
        return Value;
    }
}
