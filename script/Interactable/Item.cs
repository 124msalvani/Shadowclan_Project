using Godot;
using System;

public partial class Item : Interactable
{
    [Export] public string ItemID;
    public override void OnClicked()
    {
        GD.Print($"item {ItemID} clicked");
    }
}
