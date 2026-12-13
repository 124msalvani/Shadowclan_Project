/*******************************************************************/
/* Filename: InventoryController.cs */
/* Author: Jasper Thompson */
/* Major: GameDev/Animation */
/* Creation Date: November 29, 2026 */
/* Last Modified: December 13, 2026 */
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Controls visiblitiy of GUI and its respected collected items */
/*******************************************************************/
using Godot;
using System;

public partial class InventoryController : GridContainer
{
    //array of \slot elements
    [Export] private InventorySlot[] _slotItems;

    /*
    Name: _Ready
    Description: gets current scene, calls for display
    Parameters: None
    Returns: None
    */
    public override void _Ready()
    {
        GetTree().SceneChanged += CheckScene;
        CallDeferred(nameof(CheckScene)); //google ai 12/13/26 searched "how to stop my autoload from showing in certain scenes"
                                          //helps if scene hasn't loaded by time this is called
        DisplayItems();
        //update inventory when state changes
        Story.Instance.StateChanged += (_, _) => DisplayItems();
    }

    /*
    Name: CheckScene
    Description: gets current scene and only displays in game
    Parameters: None
    Returns: None
    */
    private void CheckScene()
    {
        string sceneName = GetTree().CurrentScene.SceneFilePath; //was using .Name and the scene name but it didnt like that

        GD.Print("Scene: " + sceneName);
        if (sceneName == "res://scene/ui/main_menu_scene.tscn" || sceneName == "res://scene/ui/pause_menu.tscn")
        {
            GetParent<CanvasLayer>().Visible = false;//I dont know how to do this another way :\
            GD.Print("Hide Inventory");
        }
        else
        {
            GetParent<CanvasLayer>().Visible = true;
            GD.Print("Show Inventory");
        }
    }

    /*
    Name: DisplayItems
    Description: display collected items
    Parameters: None
    Returns: None
    */
    public void DisplayItems()
    {
        //slot index
        int slotIndex = 0;

        //if item is collected add to inventory slot and move to next empty slot
        foreach ((string id, ItemData item) in Story.Instance.Items)
            if (Story.Instance.State[$"got-{id}"] == "true")
                _slotItems[slotIndex++].SetItem(item.Portrait);
    }
}
