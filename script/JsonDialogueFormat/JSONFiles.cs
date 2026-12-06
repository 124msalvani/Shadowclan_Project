/// File:       JSONFiles.cs
/// Author:     Willow Buckley
/// Version:    2
/// Changes:    Remove pointless CharacterDialogue class
/// Modified:   2026.11.29
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Defines record and class types for the different types
///             of JSON files used by the dialogue system.

using Godot;

public record CharacterProfile(string Name, string InitialState, Texture2D portrait);

public record ItemData(string Name, string Desc, DialogueNode[] Pickup, Texture2D portrait);
