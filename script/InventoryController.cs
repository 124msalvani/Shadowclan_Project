using Godot;
using System;

public partial class InventoryController : GridContainer
{
    //array of \slot elements
    [Export] private InventorySlot[] _slotItems;

    public override void _Ready()
    {
        DisplayItems();
        //update inventory when state changes
        Story.Instance.StateChanged += (_, _) => DisplayItems();
    }

    //display collected items
    public void DisplayItems()
    {
        //clear slots
        // foreach (var slot in _slotItems)
        //     slot.SetItem(null);

        //slot index
        int slotIndex = 0;

        //if item is collected add to inventory slot and move to next empty slot
        foreach ((string id, ItemData item) in Story.Instance.Items)
            if (Story.Instance.State[$"got-{id}"] == "true")
                _slotItems[slotIndex++].SetItem(item.Portrait);
    }
}
