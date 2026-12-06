/// File:       Story.cs
/// Author:     Willow Buckley
/// Version:    1
/// Modified:   2026.12.06
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Defines the global Story singleton, which contains
///             information about characters and items, and the current
///             state of the story.

using Godot;
using System;
using System.Collections.Generic;

public partial class Story : Node
{
    public static Story Instance {get; private set;}

    public Dictionary<string, CharacterProfile> Characters {get; private set;}
    public Dictionary<string, ItemData> Items {get; private set;}
    public Dictionary<string, string> State {get; set;}

    public override void _Ready()
    {
        if (Instance is null)
            Instance = this;
        else {
            QueueFree();
            return;
        }
        //! if we were making a bigger project, it would be worth scanning
        //! the character and item folders for names and intializing them 
        //! as IDs, but we only have 4 characters (and You)
        string[] characterIds = ["arthur", "conductor", "elias", "vivienne", "you"];
        foreach (string characterId in characterIds) {
            CharacterProfile cProfile = JSONLoader.Instance.GetCharacterProfileData(characterId);
            Characters.Add(characterId, cProfile);
            State.Add($"{characterId}-state", cProfile.InitialState);
        }
        string[] itemIds = ["key", "photo", "ticket"];
        foreach (string itemId in itemIds) {
            // UNCOMMENT WHEN ALL THE ITEM JSONS HAVE BEEN WRITTEN!
            ItemData iData = JSONLoader.Instance.GetItemData(itemId);
            Items.Add(itemId, iData);
            State.Add($"got-{itemId}", "false");
        }
        // UNCOMMENT WHEN story.json HAS BEEN WRITTEN!
        foreach (var (key, value) in JSONLoader.Instance.GetStoryStateInitializers())
            State.Add(key, value);
    }

    public string GetCharacterName(string characterID)
    {
        if (!Characters.ContainsKey(characterID)) {
            GD.PrintErr($"tried to find name of nonexistent character '{characterID}'");
            return "IAMERROR";
        }
        return Characters[characterID].Name;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }
}
