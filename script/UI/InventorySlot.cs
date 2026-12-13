/*******************************************************************/
/* Filename: InventorySlot.cs */
/* Author: Jasper Thompson */
/* Major: GameDev/Animation */
/* Creation Date: November 29, 2026 */
/* Last Modified: December 13, 2026 */
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Controls texture of slot icons */
/*******************************************************************/
using Godot;
using System;

public partial class InventorySlot : Control
{
	private TextureRect _itemIcon;

    /*
    Name: _Ready
    Description: set slot texture
    Parameters: None
    Returns: None
    */
    public override void _Ready()
	{
		_itemIcon = GetNode<TextureRect>("SlotItem/SlotIcon");
	}

    /*
    Name: SetItem
    Description: changes texture icon
    Parameters: Texture2D
    Returns: None
    */
    public void SetItem(Texture2D slotTexture)
	{
		_itemIcon.Texture = slotTexture;
	}
}
