/// File:       Story.cs
/// Author:     Willow Buckley
/// Version:    2
/// Changes:    Add signal for state change
/// Modified:   2026.12.11
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Defines the global Story singleton, which contains
///             information about characters and items, and the current
///             state of the story.

using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

public partial class Story : Node
{
	public static Story Instance {get; private set;}

	public Dictionary<string, CharacterProfile> Characters {get; init;} = [];
	public Dictionary<string, ItemData> Items {get; init;} = [];
	public StoryStateDictionary State {get; init;} = [];

	[Signal]
	public delegate void StateChangedEventHandler(string key, string value);

	public override void _Ready()
	{
		if (Instance is null)
			Instance = this;
		else {
			QueueFree();
			return;
		}

		State.Changed += (key, value) => {
			GD.Print($"[STORY] \"{key}\" = \"{value}\"");
			EmitSignal(SignalName.StateChanged, [key, value]);
		};

		//! if we were making a bigger project, it would be worth scanning
		//! the character and item folders for names and intializing them 
		//! as IDs, but we only have 4 characters (and You)
		string[] characterIds = ["arthur", "conductor", "elias", "vivienne", "you"];
		foreach (string characterId in characterIds) {
			CharacterProfile cProfile = JSONLoader.Instance.GetCharacterProfileData(characterId);
			Characters.Add(characterId, cProfile);
			State.Add($"{characterId}-state", cProfile.InitialState);
		}
		string[] itemIds = ["key", "photo", "ticket", "manifest"];
		foreach (string itemId in itemIds) {
			ItemData iData = JSONLoader.Instance.GetItemData(itemId);
			Items.Add(itemId, iData);
			State.Add($"got-{itemId}", "false");
		}
		foreach (var (key, value) in JSONLoader.Instance.GetStoryStateInitializers())
			State.Add(key, value);
	}

	public string GetCharacterName(string characterID)
	{
		characterID = characterID.ToLower(); // allow case-unsensitivity
		if (!Characters.ContainsKey(characterID)) {
			GD.PrintErr($"tried to find name of nonexistent character '{characterID}'");
			return "IAMERROR";
		}
		return Characters[characterID].Name;
	}

	public Texture2D GetCharacterPortait(string characterID)
	{
		characterID = characterID.ToLower();
		return Characters[characterID]?.Portrait ?? Characters["you"].Portrait;
	}
}

/// Wrapper around a Dictionary<string,string> which invokes a C# event when
/// anything about it is modified
public class StoryStateDictionary
: IDictionary<string,string>
{
	public delegate void ChangedEventHandler(string key, string value);
	public event ChangedEventHandler Changed; 

	Dictionary<string,string> dict = [];
	public string this[string key]
	{
		get => dict[key];
		set
		{
			dict[key] = value;
			Changed.Invoke(key, value);
        }
    }

//! == EVERYTHING BELOW HERE WAS GENERATED VIA THE OMNISHARP LANGUAGE SERVER'S "implement interface through `dict`" OPTION
//     the only thing i added was `Changed.Invoke()` whenever the dictionary was modified
//     what a handy feature!

    public ICollection<string> Keys => ((IDictionary<string, string>)dict).Keys;

    public ICollection<string> Values => ((IDictionary<string, string>)dict).Values;

    public int Count => ((ICollection<KeyValuePair<string, string>>)dict).Count;

    public bool IsReadOnly => ((ICollection<KeyValuePair<string, string>>)dict).IsReadOnly;

    public void Add(string key, string value)
    {
        ((IDictionary<string, string>)dict).Add(key, value);
		Changed.Invoke(key, value);
    }

    public void Add(KeyValuePair<string, string> item)
    {
        ((ICollection<KeyValuePair<string, string>>)dict).Add(item);
		Changed.Invoke(item.Key, item.Value);
    }

    public void Clear()
    {
        throw new NotImplementedException("there is no reason to Clear the Story State Dictionary");
    }

    public bool Contains(KeyValuePair<string, string> item)
    {
        return ((ICollection<KeyValuePair<string, string>>)dict).Contains(item);
    }

    public bool ContainsKey(string key)
    {
        return ((IDictionary<string, string>)dict).ContainsKey(key);
    }

    public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
    {
        ((ICollection<KeyValuePair<string, string>>)dict).CopyTo(array, arrayIndex);
    }

    public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
    {
        return ((IEnumerable<KeyValuePair<string, string>>)dict).GetEnumerator();
    }

    public bool Remove(string key)
    {
		Changed.Invoke(key, null);
        return ((IDictionary<string, string>)dict).Remove(key);
    }

    public bool Remove(KeyValuePair<string, string> item)
    {
		Changed.Invoke(item.Key, null);
        return ((ICollection<KeyValuePair<string, string>>)dict).Remove(item);
    }

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out string value)
    {
        return ((IDictionary<string, string>)dict).TryGetValue(key, out value);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)dict).GetEnumerator();
    }
}
