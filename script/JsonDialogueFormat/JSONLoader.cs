/// File:       JSONLoader.cs
/// Author:     Willow Buckley
/// Version:    2
/// Changes:    Implement GetCharacterDialogueForState
/// Modified:   2026.11.29
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Loads in JSON and turns it into C# types
///             used by the dialogue system.

using System;
using Godot;
using System.Text.Json.Nodes;
using System.Collections.Generic;

public partial class JSONLoader : Node 
{
    public static JSONLoader Instance {get; private set;}

    public override void _Ready()
    {
        if (Instance is null)
            Instance = this;
        else
            QueueFree();
    }

    public List<(string,string)> GetStoryStateInitializers()
    {
        string jsonPath = "res://resource/story.json";
        FileAccess storyJson = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);
        JsonObject obj = JsonNode.Parse(storyJson.GetAsText()).AsObject();
        List<(string,string)> list = [];
        foreach (var (key, value) in obj)
            list.Add((key, value.GetValue<string>()));
        return list;
    }

    public ItemData GetItemData(string item)
    {
        string jsonPath     = $"res://resource/item/{item}/item.json",
               portraitPath = $"res://resource/item/{item}/portrait.png";
        Texture2D itemPortrait = ResourceLoader.Load<Texture2D>(portraitPath, "Godot.Texture2D");
        FileAccess itemJson = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);
        JsonObject obj = JsonNode.Parse(itemJson.GetAsText()).AsObject();
        return new ItemData(
            obj["name"].GetValue<string>(),
            obj["desc"].GetValue<string>(),
            DialogueNode.FromJSONArray(obj["pickup"].AsArray()),
            itemPortrait);
    }

    public CharacterProfile GetCharacterProfileData(string character)
    {
        string filePath     = $"res://resource/character/{character}/profile.json",
               portraitPath = $"res://resource/character/{character}/portrait.png";
        FileAccess profileJson = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
        Texture2D characterPortrait = ResourceLoader.Load<Texture2D>(portraitPath, "Godot.Texture2D");
        JsonNode obj = JsonNode.Parse(profileJson.GetAsText()).AsObject();
        return new CharacterProfile(
            obj["name"].GetValue<string>(),
            obj["initial-state"].GetValue<string>(),
            characterPortrait);
    }

    public DialogueNode[] GetCharacterDialogueForState(string character, string state)
    {
        try {
            string filePath = $"res://resource/character/{character}/dialogue.json";
            FileAccess dialogueJson = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
            JsonNode obj = JsonNode.Parse(dialogueJson.GetAsText()).AsObject();
            return DialogueNode.FromJSONArray(obj[state].AsArray());
        } catch (Exception e)
        {
            GD.PrintErr($"could not get \"{state}\" dialogue for character \"{character}\", exception: {e}");
            return [];
        }
    }
}
