using Godot;
using System;

public partial class Interactable : Node2D
{
    [Export] public Sprite2D Sprite {get; set;}
    [Export] public Area2D ClickArea {get; set;}

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        ClickArea.InputPickable = true;
        ClickArea.InputEvent += (v, @event, i) => {
            if (@event.IsActionReleased("Click") && !DialogueRunner.Instance.RunningDialogue)
                OnClicked();
        };
    }

    public virtual void OnClicked() {}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }
}
