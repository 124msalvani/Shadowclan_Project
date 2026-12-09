using Godot;
using System;

public partial class SceneChange : Node
{
    [Export]
    private AudioStream _doorAudio;

    //collisionPosition needs to get replaced with the door's position?
    /*
     * OneshotAudio doorSFX = new OneshotAudio();
                        GetTree().CurrentScene.AddChild(doorSFX);
                        doorSFX.InitializeObject(doorSFX, collisionPosition, 100);
     * 
     * 
     * 
     */
}
