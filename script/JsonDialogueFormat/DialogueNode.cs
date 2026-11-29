/// File:       DialogueNode.cs
/// Author:     Willow Buckley
/// Version:    1
/// Modified:   2026.11.29
/// Course:     CPSC 240
/// Instructor: Professor Jacklitsch
/// Project:    Mystery Game
/// Purpose:    Defines a tagged union type for the nodes
///             used by the dialogue system.
/// Notes:      C# 15 has built-in union types, but Godot
///             doesn't support that version, so I had to
///             go looking for a way to implement them in
///             older versions. I found a guide to the
///             pattern I use here tucked away in some
///             organization's coding guidelines page on
///             a github.io URL.
///             https://messerli-informatik-ag.github.io/code-style/algebraic-datatypes.html

// TODO: document the way to use this

using System;
using System.Collections.Generic;

public abstract record DialogueNode
{
    private DialogueNode() {} // private constructor
    
    /// Abstract Function: Match
    /// Purpose: Delegate callbacks to possible types of node.
    public abstract TResult Match<TResult>(
        Func<MessageNode,   TResult> msg,
        Func<NarrationNode, TResult> narration,
        Func<ChoiceNode,    TResult> choice,
        Func<UpdateNode,    TResult> update,
        Func<IfNode,        TResult> if_
    );

    public sealed record MessageNode(
        string Speaker,
        string Msg,
        string Alias = null
    ) : DialogueNode
    {
        // this is an annoying amount of boilerplate, but every type needs
        // to override this function.
        public override TResult Match<TResult>(
            Func<MessageNode,   TResult> msg,
            Func<NarrationNode, TResult> narration,
            Func<ChoiceNode,    TResult> choice,
            Func<UpdateNode,    TResult> update,
            Func<IfNode,        TResult> if_
        ) => msg(this);
    }

    public sealed record NarrationNode(
        string Msg
    ) : DialogueNode
    {
        public override TResult Match<TResult>(
            Func<MessageNode,   TResult> msg,
            Func<NarrationNode, TResult> narration,
            Func<ChoiceNode,    TResult> choice,
            Func<UpdateNode,    TResult> update,
            Func<IfNode,        TResult> if_
        ) => narration(this);

    }

    public sealed record ChoiceNode(
        Dictionary<string, DialogueNode[]> Opts
    ) : DialogueNode
    {
        public override TResult Match<TResult>(
            Func<MessageNode,   TResult> msg,
            Func<NarrationNode, TResult> narration,
            Func<ChoiceNode,    TResult> choice,
            Func<UpdateNode,    TResult> update,
            Func<IfNode,        TResult> if_
        ) => choice(this);

    }

    public sealed record UpdateNode(
        string Key,
        string Value
    ) : DialogueNode
    {
        public override TResult Match<TResult>(
            Func<MessageNode,   TResult> msg,
            Func<NarrationNode, TResult> narration,
            Func<ChoiceNode,    TResult> choice,
            Func<UpdateNode,    TResult> update,
            Func<IfNode,        TResult> if_
        ) => update(this);

    }

    public sealed record IfNode(
        string Key,
        string Value,
        DialogueNode[] Then,
        DialogueNode[] Else = null
    ) : DialogueNode
    {
        public override TResult Match<TResult>(
            Func<MessageNode,   TResult> msg,
            Func<NarrationNode, TResult> narration,
            Func<ChoiceNode,    TResult> choice,
            Func<UpdateNode,    TResult> update,
            Func<IfNode,        TResult> if_
        ) => if_(this);

    }
}
