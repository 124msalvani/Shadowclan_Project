/********************************************************************************************/
/*  File: Door.cs
/*  Author:  Maggie Salvani
/*  Major:   Game Development
/*  Creation Date:   12/9/26
/*  Last Modified:   12/10/26
/*  Section: CPSC320 
/*  Professor Name:  Prof. Jacklitsch
/*  Assignment: Project 2: Group Project - A Dialogic Adventure */
/*  Purpose:	
/********************************************************************************************/

using Godot;
using System;

public partial class Door : Interactable
{
    [Export] 
    public string GoesTo {  get; set; }

    [Export]
    private AudioStream _doorAudio;

    public override void OnClicked()
    {
        GD.Print("Door clicked!");


        if (!string.IsNullOrEmpty(GoesTo))
        {
            OneshotAudio doorSFX = new OneshotAudio();
            GetTree().Root.AddChild(doorSFX);
            doorSFX.InitializeObject(_doorAudio, GlobalPosition, 1000);


            LoadManager loadManager = GetTree().Root.GetNode<LoadManager>("/root/LoadManager");
            loadManager.BeginLoadProcess(GoesTo);
        }

        else
        {
            //add locked door sound
            GD.Print("This door doesn't go anywhere, put a dialogue box that says this or smth.");
        }
    }
}
