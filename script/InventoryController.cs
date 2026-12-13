using Godot;
using System;

public partial class InventoryController : GridContainer
{
    //array of \slot elements
    [Export] private InventorySlot[] _slotItems;

    //item elements
    [Export] private Texture2D _keyItem;
    [Export] private Texture2D _ticketItem;
    [Export] private Texture2D _photoItem;

    public override void _Ready()
    {
        DisplayItems();
        //update inventory when state changes
        Story.Instance.StateChanged += (key, value) => DisplayItems();
    }

    //display collected items
    public void DisplayItems()
    {
        //clear slots
        foreach (var slot in _slotItems)
        {
            slot.SetItem(null);
        }

        //slot index
        int slotIndex = 0;

        //if item is collected add to inventory slot and move to next empty slot
        if (Story.Instance.State["got-key"] == "true")
        {
            _slotItems[slotIndex++].SetItem(_keyItem);
        }

        if (Story.Instance.State["got-ticket"] == "true")
        {
            _slotItems[slotIndex++].SetItem(_ticketItem);
        }

        if (Story.Instance.State["got-photo"] == "true")
        {
            _slotItems[slotIndex++].SetItem(_photoItem);
        }
    }
}
