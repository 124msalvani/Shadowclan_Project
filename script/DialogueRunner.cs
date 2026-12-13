/// File:       DialogueRunner.cs
/// Author:     Willow Buckley
/// Version:    1
/// Modified:   2026.12.13
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Runs dialogue

using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class DialogueRunner : Node
{
    public static DialogueRunner Instance {get; private set;}

    public bool RunningDialogue {get; private set;} = false;

    PackedScene dialogueInterfacePackedScene = GD.Load<PackedScene>("res://scene/ui/dialogue_interface.tscn");
    CanvasLayer layer = new CanvasLayer();

    // dialogue is a tree. a tree over time is a stack
    Stack<DialogueNode> runSequence = [];
    DialogueInterface dialogueInterface;    

    public override void _Ready()
    {
        Instance = this;
        Callable.From(()=>GetTree().Root.AddChild(layer)).CallDeferred();
    }

    /// Instantiate the dialogue interface and begin displaying dialogue
    public void BeginDialogue(DialogueNode[] sequence)
    {
        RunningDialogue = true;

        dialogueInterface = dialogueInterfacePackedScene.Instantiate<DialogueInterface>();
        layer.AddChild(dialogueInterface);

        PushSequence(sequence);
        Next();
    }

    /// Interpret the next DialogueNode in the stack
    public void Next(string choice = null)
    {
        if (runSequence.Count == 0)
        {
            EndDialogue();
            return;
        }

        if (choice is not null)
            ResolveChoice(choice);

        DialogueNode dNode = runSequence.Pop();
        bool immediateNext = false;
        dNode.Match(
            msg => dialogueInterface.DisplayDialogue(msg),
            narration => dialogueInterface.DisplayDialogue(narration),
            choice => {
                dialogueInterface.DisplayDialogue(choice);
                runSequence.Push(choice); // put choice back on the stack so it can be resolved
            },
            update => {
                Story.Instance.State[update.Key] = update.Value;
                immediateNext = true;
            },
            if_ => {
                if (Story.Instance.State[if_.Key] == if_.Value)
                    PushSequence(if_.Then);
                else if (if_.Else is not null)
                    PushSequence(if_.Else);
                immediateNext = true;
            }
        );
        if (immediateNext)
            Next();
    }

    /// resolve a choice node at the top of dialogue stack
    void ResolveChoice(string choice)
    {
        if (runSequence.Peek() is DialogueNode.ChoiceNode choiceNode)
        {
            if (choiceNode.Opts.TryGetValue(choice, out DialogueNode[] sequence))
            {
                runSequence.Pop();
                PushSequence(sequence);
            }
            else GD.PrintErr($"couldn't resolve choice with \"{choice}\"");
        }
        else GD.PrintErr("tried to resolve choice but no choice was on stack");
    }

    /// Stop running dialogue
    void EndDialogue()
    {
        dialogueInterface.QueueFree();
        RunningDialogue = false;
    }

    /// Prepend a DialogueNode sequence to the beginning of the dialogue stack
    void PushSequence(DialogueNode[] sequence)
    {
        foreach (DialogueNode dNode in sequence.Reverse())
            runSequence.Push(dNode);
    }

}
