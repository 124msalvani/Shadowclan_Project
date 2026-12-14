/********************************************************************************************/
/*  File: PauseMenu.cs
 *  Author: Prof. Jacklitsch
 *  Current Author: Maggie Salvani
/*  Creation Date:   10/29/26
/*  Last Modified:   12/9/26
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Controls visiblitiy of menus upon player interaction */
/********************************************************************************************/

using Godot;
using System;


public partial class PauseMenu : Control
{
    [Export]
    private HSlider _volumeSlider;
    [Export]
    private Button _resumeButton;
    [Export]
    private Button _quitButton;

    // Called when the node enters the scene tree for the first time.
    /* 
    * Name: _Ready
    * Description: On initalization, connects pause menu buttons, initalizes volume slider and connects to UpdateVolume
    * Parameters: None
    * Returns: None
    */
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Pausable;

        _resumeButton.ButtonUp += TogglePause;

        _volumeSlider.Value = MusicGlobalVariables.GameVolume;
        UpdateVolume(MusicGlobalVariables.GameVolume);

        _volumeSlider.ValueChanged += UpdateVolume;

        _quitButton.Pressed += ReturnToMainMenu;

    }
    /* 
    * Name: _Input
    * Description: Checks for Pause input, calls TogglePause when detected
    * Parameters: InputEvent @event, input event (ex. Key being pressed)
    * Returns: None
    */
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("Pause"))
        {
            GD.Print("pause input detected");
            TogglePause();
        }
    }

    /* 
    * Name: TogglePause
    * Description: Toggles the game's paused state, makes pause menu visible/not visible
    * Parameters: None
    * Returns: None
    */
    public void TogglePause()
    {
        if (GetTree().Paused == false)
        {
            if (DialogueRunner.Instance.RunningDialogue) // do not allow pause during dialogue
                return;
            this.Visible = true;
            ProcessMode = ProcessModeEnum.WhenPaused;
            GetTree().Paused = true;
        }
        else
        {
            this.Visible = false;
            ProcessMode = ProcessModeEnum.Pausable;
            GetTree().Paused = false;
        }
    }

    /* 
    * Name: UpdateVolume
    * Description: Ipdates global volume using new volume, applies audio to master bus
    * Parameters: double newVolume, new volume selected
    * Returns: None
    */
    //# Shout out to Google AI for stating that the paramter must be a double, not a float,
    //#   contrary to Godot's engine's tips (likely a GDScript/C# difference)
    public void UpdateVolume(double newVolume)
    {
        MusicGlobalVariables.GameVolume = (float)newVolume;
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), MusicGlobalVariables.GameVolume);
    }

    /* 
    * Name: ReturnToMainMenu
    * Description: When called, returns to main Menu
    * Parameters: None
    * Returns: None
    */
    public void ReturnToMainMenu()
    {
        TogglePause();
        GetTree().ChangeSceneToFile("res://scene/ui/main_menu_scene.tscn");
    }
}
