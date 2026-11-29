/// File:       JSONFiles.cs
/// Author:     Willow Buckley
/// Version:    1
/// Modified:   2026.11.29
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Defines record and class types for the different types
///             of JSON files used by the dialogue system.

using Godot;

public record CharacterProfileData(string Name, string InitialState);

public record ItemData(string Name, string Desc, DialogueNode[] Pickup);

public class CharacterDialogue
{
    private readonly string JSONPath;
    
    public CharacterDialogue(string character)
    {
        JSONPath = $"res://resource/character/{character}/dialogue.json";
        if (!FileAccess.FileExists(JSONPath))
            GD.PrintErr($"Character dialogue file \"{JSONPath}\" not found! Things will break!");
    }

    /// Function:   GetDialogueForState
    /// Purpose:    Get a character's dialogue sequence corresponding to
    ///             a given value of the character's state
    /// Parameters:
    ///     state:  Value of the character's state variable
    /// Return:     Dialogue sequence
    public DialogueNode[] GetDialogueForState(string state)
    {
        return JSONLoader.Instance.GetCharacterDialogueForState(JSONPath, state);
    }
}
