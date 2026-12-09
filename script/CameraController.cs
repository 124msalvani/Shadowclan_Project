/*******************************************************************/
/* Filename: CameraController.cs */
/* Author: Ryan Genevie */
/* Current Author: Maggie Salvani
/* Major: GameDev/Animation */
/* Creation Date: 11/23/26 */
/* Last Modified: 12/8/26*/
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Give movement to the Camera2D node in the project tree */
/*******************************************************************/



using Godot;
using System;

public partial class CameraController : Camera2D
{
    [Export]
    public float MoveSpeed { get; set; } = 200f;

    [Export]
    public CollisionShape2D backgroundCollider;
    
    
    public override void _Process(double delta)
    {
        // GD.Print(GetViewport().GetMousePosition());
        //#Citation: Google Search: godot 2d c# get dimensions of an area2d with a collider
        //Getting BackgroundCollider for border
        RectangleShape2D rectangle = (RectangleShape2D)backgroundCollider.Shape;
        Vector2 borderPosition = backgroundCollider.GlobalPosition;
        //Fixing scaling messing things up
        Vector2 borderSize = rectangle.Size * backgroundCollider.GlobalScale;

        //Setting camera limits using the BackgroundCollider
        LimitLeft = (int)(borderPosition.X - borderSize.X / 2);
        LimitRight = (int)(borderPosition.X + borderSize.X / 2);
        LimitTop = (int)(borderPosition.Y - borderSize.Y / 2);
        LimitBottom = (int)(borderPosition.Y + borderSize.Y / 2);


        // Found the 'GetVector' function from Google's AI overview
        Vector2 direction = Vector2.Zero;
        direction = Input.GetVector("MoveLeft", "MoveRight", "MoveUp", "MoveDown");
        
        //#Citation: Google Search: godot mouse panning when you get to edges of camera in c#
        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 mousePosition = GetViewport().GetMousePosition();

        if (mousePosition.X < 20)
        {
            direction.X = -1;
        }
        else if (mousePosition.X > viewportSize.X - 20)
        {
            direction.X = 1;
        };

        Position += direction * MoveSpeed * (float)delta;
    }


}
