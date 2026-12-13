/********************************************************************************************/
/*  File: Door.cs
/*  Author:  Maggie Salvani
/*  Major:   Game Development
/*  Creation Date:   12/9/26
/*  Last Modified:   12/12/26
/*  Section: CPSC320 
/*  Professor Name:  Prof. Jacklitsch
/*  Assignment: Project 2: Group Project - A Dialogic Adventure */
/*  Purpose:	Door interactable to move between scenes.
/********************************************************************************************/

using Godot;
using System;

public partial class Door : Interactable
{
    [Export] 
    public string GoesTo {  get; set; }

    [Export]
    private AudioStream _doorAudio;

    [Export]
    private AudioStream _lockedAudio;

    [Export]
    public bool prerequisiteToOpen = false;

    [Export]
    public string prerequisiteKey;
    [Export]
    public string prerequisiteValue;

    public override void OnClicked()
    {

        if (prerequisiteToOpen)
        {
            bool canOpen = Story.Instance.State[prerequisiteKey] == prerequisiteValue;
            if (!canOpen)
            {
                OneshotAudio doorSFX = new OneshotAudio();
                GetTree().Root.AddChild(doorSFX);
                doorSFX.InitializeObject(_lockedAudio, GlobalPosition, 1000);
                return;
            }
            prerequisiteToOpen = false;
        } 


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
            OneshotAudio doorSFX = new OneshotAudio();
            GetTree().Root.AddChild(doorSFX);
            doorSFX.InitializeObject(_lockedAudio, GlobalPosition, 1000);
        }
    }
}
