using Godot;
using System;

public partial class Door : Interactable
{
    [Export] public PackedScene GoesTo;
    public override void OnClicked()
    {
        GD.Print($"door to {GoesTo.ResourcePath} clicked");
    }
}
