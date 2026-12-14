/*******************************************************************/
/* Filename: MainMenuScene.cs */
/* Author: Jasper Thompson */
/* Major: GameDev/Animation */
/* Creation Date: November 28, 2026 */
/* Last Modified: December 13, 2026 */
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Controls visiblitiy of menus upon player interaction */
/*******************************************************************/
using Godot;
using System;

public partial class MainMenuScene : Control
{
    //button refs
    [Export]
    private Button _startButton;

    [Export]
    private Button _optionsButton;

    [Export]
    private Button _creditsButton;

    [Export]
    private Button _homeButton;

    [Export]
    private Button _homeButton1; //for credits menu home button

    [Export]
    private Button _exitButton;

    [Export]
    public string GoesTo { get; set; }

    //menu refs
    [Export]
    private TextureRect _mainMenu;

    [Export]
    private TextureRect _optionsMenu;

    [Export]
    private TextureRect _creditsMenu;



    //Maggie Salvani Edit: Added Volume Slider
    [Export]
    private HSlider _volumeSlider;

    /*
    Name: _Ready
    Description: set menus and when button is pressed send signal
    Parameters: None
    Returns: None
    */
    public override void _Ready()
    {
        ////set menus
        _mainMenu.Visible = true;
        _optionsMenu.Visible = false;
        _creditsMenu.Visible = false;

        //set signals
        _startButton.Pressed += StartGame;
        _optionsButton.Pressed += OptionsMenu;
        _creditsButton.Pressed += CreditsMenu;
        _homeButton.Pressed += MainMenu;
        _homeButton1.Pressed += MainMenu;
        _exitButton.Pressed += ExitGame;


        //Volume Slider
        _volumeSlider.Value = MusicGlobalVariables.GameVolume;
        UpdateVolume(MusicGlobalVariables.GameVolume);
        _volumeSlider.ValueChanged += UpdateVolume;
    }

    /*
    Name: StartGame
    Description: Switches Scene to Game Scene
    Parameters: None
    Returns: None
    */
    public void StartGame()
    {
        if (!string.IsNullOrEmpty(GoesTo))
        {
            LoadManager loadManager = GetTree().Root.GetNode<LoadManager>("/root/LoadManager");
            loadManager.BeginLoadProcess(GoesTo);
        }
    }

    /*
    Name: OptionsMenu
    Description: sets options menu to visible
    Parameters: None
    Returns: None
    */
    public void OptionsMenu()
    {
        _optionsMenu.Visible = true;
        _creditsMenu.Visible = false;
        _mainMenu.Visible = false;
    }

    /*
    Name: CreditsMenu
    Description: sets credits menu to visible
    Parameters: None
    Returns: None
    */
    public void CreditsMenu()
    {
        _creditsMenu.Visible = true;
        _mainMenu.Visible = false;
        _optionsMenu.Visible = false;
    }

    /*
    Name: MainMenu
    Description: sets main menu to visible
    Parameters: None
    Returns: None
    */
    public void MainMenu()
    {
        _mainMenu.Visible = true;
        _optionsMenu.Visible = false;
        _creditsMenu.Visible = false;
    }

    /*
    Name: ExitGame
    Description: closes program
    Parameters: None
    Returns: None
    */
    public void ExitGame()
    {
        GetTree().Quit();
    }

    /* 
    * Name: UpdateVolume
    * Description: Updates the volume at the bus using the global gamevolume and sets it to the new volume
    * Parameters: double newVolume, new volume number
    * Returns: None
    */
    public void UpdateVolume(double newVolume)
    {
        MusicGlobalVariables.GameVolume = (float)newVolume;
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), MusicGlobalVariables.GameVolume);
    }
}
