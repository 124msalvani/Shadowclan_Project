using Godot;
using System;

public partial class Character : Interactable
{
    [Export] public string CharacterID;
    public override void OnClicked()
    {
        GD.Print($"character {CharacterID} clicked");
    }
}
