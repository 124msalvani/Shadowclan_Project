/// File:       DialogueNode.cs
/// Author:     Willow Buckley
/// Version:    3
/// Changes:    Add Match function that takes Action arguments instead of Func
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
using System.Text.Json.Nodes;
using Godot;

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
    /// Abstract Function: Match (Action version)
    /// Like the Func version but callbacks don't need to return anything
    public abstract void Match(
        Action<MessageNode  > msg,
        Action<NarrationNode> narration,
        Action<ChoiceNode   > choice,
        Action<UpdateNode   > update,
        Action<IfNode       > if_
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
        public override void Match(
            Action<MessageNode  > msg,
            Action<NarrationNode> narration,
            Action<ChoiceNode   > choice,
            Action<UpdateNode   > update,
            Action<IfNode       > if_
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
        public override void Match(
            Action<MessageNode  > msg,
            Action<NarrationNode> narration,
            Action<ChoiceNode   > choice,
            Action<UpdateNode   > update,
            Action<IfNode       > if_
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
        public override void Match(
            Action<MessageNode  > msg,
            Action<NarrationNode> narration,
            Action<ChoiceNode   > choice,
            Action<UpdateNode   > update,
            Action<IfNode       > if_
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
        public override void Match(
            Action<MessageNode  > msg,
            Action<NarrationNode> narration,
            Action<ChoiceNode   > choice,
            Action<UpdateNode   > update,
            Action<IfNode       > if_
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
        public override void Match(
            Action<MessageNode  > msg,
            Action<NarrationNode> narration,
            Action<ChoiceNode   > choice,
            Action<UpdateNode   > update,
            Action<IfNode       > if_
        ) => if_(this);
    }

    public static DialogueNode[] FromJSONArray(JsonArray array)
    {
        List<DialogueNode> list = [];
        foreach (JsonNode node in array)
            list.Add(FromJSONObject(node.AsObject()));
        return list.ToArray();
    }

    public static DialogueNode FromJSONObject(JsonObject obj)
    {
        string type = obj["type"].GetValue<string>();
        switch (type)
        {
            case "msg":
                return new MessageNode(
                    obj["spkr"].GetValue<string>(),
                    obj["msg"].GetValue<string>(),
                    obj["alias"]?.GetValue<string>());

            case "narration":
                return new NarrationNode(
                    obj["msg"].GetValue<string>());

            case "update":
                return new UpdateNode(
                    obj["key"].GetValue<string>(),
                    obj["value"].GetValue<string>());

            case "choice":
                Dictionary<string, DialogueNode[]> opts = [];
                foreach (var (key, value) in obj["opts"].AsObject()) {
                    opts.Add(key, FromJSONArray(value.AsArray()));
                }
                return new ChoiceNode(opts);

            case "if":
                JsonArray elseArray = obj["else"]?.AsArray();
                DialogueNode[] else_ = null;
                if (elseArray is not null)
                    else_ = FromJSONArray(elseArray);
                return new IfNode(
                    obj["key"].GetValue<string>(),
                    obj["value"].GetValue<string>(),
                    FromJSONArray(obj["then"].AsArray()),
                    else_);

            default:
                throw new Exception($"Invalid DialogueNode type \"{type}\"");
        }
    }

}
