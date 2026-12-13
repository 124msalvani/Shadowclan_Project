using Godot;
using System;

public partial class Item : Interactable
{
    [Export] public string ItemID;
    
    public override void _Ready()
    {
        base._Ready();
        if (Story.Instance.State[$"got-{ItemID}"] == "true")
            Sprite.Hide();
    }

    public override void OnClicked()
    {
        if (Story.Instance.State[$"got-{ItemID}"] == "false")
        {
            Story.Instance.State[$"got-{ItemID}"] = "true";
            Sprite.Hide();
            // TODO: run pickup dialogue from item.json
        }
    }
}
