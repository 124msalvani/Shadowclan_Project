/// Filename:    GameEnder.cs
/// Author:      Willow Buckley
/// Purpose:     Ends the Game
using Godot;
using System;

public partial class GameEnder : CanvasLayer
{
    public override void _Ready()
    {
        Story.Instance.StateChanged += (key, value) => {
            if (key == "game-won" && value == "true")
                WinGame();
        };
    }

    void WinGame()
    {
        GD.Print("WON GAME");
    }
}
