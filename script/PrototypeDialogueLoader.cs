/// bleeehhh im not properly documenting this
/// bc it is a prototype script that will not
/// be used in the final game


using Godot;
using System;

public partial class PrototypeDialogueLoader : Node
{
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_up")) {
			DialogueNode[] dialogueSequence = JSONLoader.Instance.GetCharacterDialogueForState("arthur", "waiting-for-ticket");
			foreach (DialogueNode dNode in dialogueSequence) {
				printDialogueNode(dNode);
			}
		}
	}

	void printDialogueNode(DialogueNode dNode, string indent="")
	{
		// important: your match MUST BE in this order: msg, narration, choice, update, if_.
		// this is because it's a function call with positional arguments, not a traditional
		// switch statement.
		dNode.Match(
			msg => {
				GD.Print(indent + $"{msg.Alias ?? Story.Instance.GetCharacterName(msg.Speaker)}:\n{indent}{msg.Msg}");
			},
			narration => {
				GD.Print(indent + $"* {narration.Msg}");
			},
			choice => {
				int i = 1;
				foreach (var opt in choice.Opts) {
					GD.Print(indent + $"({i++}) {opt.Key}");
					foreach (DialogueNode dNode in opt.Value)
						printDialogueNode(dNode, indent + "  ");
				}
			},
			update => {
				GD.Print(indent + $"<[STORY] {update.Key} was set to {update.Value}>");
			},
			if_ => {
				GD.Print(indent + $"IF {if_.Key} == {if_.Value} THEN:");
				foreach (DialogueNode dNode in if_.Then)
					printDialogueNode(dNode, indent + "  ");

				if (if_.Else is not null) {
					GD.Print(indent + "ELSE:");
					foreach (DialogueNode dNode in if_.Else)
						printDialogueNode(dNode, indent + "  ");
				}
			}
		);
	}
}
