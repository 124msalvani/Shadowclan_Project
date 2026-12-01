using Godot;
using System;

public partial class InventorySlot : PanelContainer
{
    private TextureRect _itemIcon;

    public override void _Ready()
    {
        _itemIcon = GetNode<TextureRect>("SlotIcon");
    }

    public override Variant _GetDragData(Vector2 atPosition) //https://docs.godotengine.org/en/stable/classes/class_control.html#class-control-private-method-get-drag-data
    {
        //if nothing in slot dont allow drag
        if(_itemIcon == null)
        {
            return default;
        }

        //temp preview when grabbing items from slots
        var itemPreview = new TextureRect //https://docs.godotengine.org/en/stable/classes/class_texturerect.html
        {
            Texture = _itemIcon.Texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            Size = new Vector2(100, 100)
        };

        //center the item on the mouse
        var control = new Control();
        control.AddChild(itemPreview);
        itemPreview.Position = -itemPreview.Size / 2;
        SetDragPreview(control);

        return this;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant dropData) //https://docs.godotengine.org/en/stable/classes/class_control.html#class-control-private-method-can-drop-data
    {
        //only excepts drops if slot
        return dropData.AsGodotObject() is InventorySlot;
    }

    public override void _DropData(Vector2 atPosition, Variant dropData) //https://docs.godotengine.org/en/stable/classes/class_control.html#class-control-private-method-drop-data
    {
        if (dropData.AsGodotObject() is InventorySlot sourceSlot)
        {
            //swap items in slots
            Texture2D tempTexture = _itemIcon.Texture;
            _itemIcon.Texture = sourceSlot._itemIcon.Texture;
            sourceSlot._itemIcon.Texture = tempTexture;
        }
    }
}
