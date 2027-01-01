using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public TextMeshProUGUI itemText;
    public List<ItemData> items = new List<ItemData>();

    // Update is called once per frame
    void Update()
    {
        itemText.text = $"Items: {items.Count: 0}\n{string.Join("\n", items.Select(i => i.itemName))}";
    }
}
