using Godot;
using System;

public partial class Character : Interactable
{
    [Export] public string CharacterID;
    public override void OnClicked()
    {
        if (Story.Instance.Characters.ContainsKey(CharacterID))
        {
            string characterState = Story.Instance.State[$"{CharacterID}-state"];
            DialogueNode[] sequence = JSONLoader.Instance.GetCharacterDialogueForState(CharacterID, characterState);
            DialogueRunner.Instance.BeginDialogue(sequence);
        }
        else GD.PrintErr($"could not find character \"{CharacterID}\"");
    }
}
