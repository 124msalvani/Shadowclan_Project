/*
 * Script Creator: Ryan Genevie
 * Creation Date: 11/23/2026
 * Purpose: Give movement to the Camera2D node in the project tree
 * 
 * NOTE - Some code may be referenced from Google's AI. All lines that do so are marked
 */

using Godot;
using System;

public partial class CameraController : Camera2D
{
    [Export]
    public float MoveSpeed { get; set; } = 200f;
    
    public override void _Process(double delta)
    {
        // Found the 'GetVector' function from Google's AI overview
        // It uses
        Vector2 direction = Input.GetVector("MoveLeft", "MoveRight", "MoveUp", "MoveDown");

        Position += direction * MoveSpeed * (float)delta;

        LimitLeft = 0;
        LimitRight = 1675;
    }
}
