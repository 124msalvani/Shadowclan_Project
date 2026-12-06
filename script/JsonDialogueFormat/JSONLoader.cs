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

	public ItemData GetItemData(string item)
	{
		string filePath = $"res://resource/item/{item}/item.json";
		FileAccess itemJson = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
		JsonObject obj = JsonNode.Parse(itemJson.GetAsText()).AsObject();
		return new ItemData(
			obj["name"].GetValue<string>(),
			obj["desc"].GetValue<string>(),
			DialogueNode.FromJSONArray(obj["pickup"].AsArray()));
	}

	public CharacterProfileData GetCharacterProfileData(string character)
	{
		string filePath = $"res://resource/character/{character}/profile.json";
		FileAccess profileJson = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
		JsonNode obj = JsonNode.Parse(profileJson.GetAsText()).AsObject();
		return new CharacterProfileData(
			obj["name"].GetValue<string>(),
			obj["initial-state"].GetValue<string>());
	}

	public DialogueNode[] GetCharacterDialogueForState(string character, string state)
	{
		string filePath = $"res://resource/character/{character}/dialogue.json";
		FileAccess dialogueJson = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
		JsonNode obj = JsonNode.Parse(dialogueJson.GetAsText()).AsObject();
		return DialogueNode.FromJSONArray(obj[state].AsArray());
	}
}
