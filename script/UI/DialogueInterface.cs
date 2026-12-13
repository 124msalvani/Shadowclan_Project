/*******************************************************************/
/* Filename: DialogueInterface.cs */
/* Authors: Jasper Thompson, Willow Buckley*/
/* Creation Date: December 07, 2026 */
/* Last Modified: December 13, 2026 */
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Handles ui dialogue display connected to dialogue nodes */
/*******************************************************************/
using Godot;
using Microsoft.VisualBasic;
using System;
using System.Diagnostics;

public partial class DialogueInterface : Control
{
    //dialogue box elements
    [Export] private TextureRect _charPortrait;
    [Export] private Button _namePlate;
    [Export] private Label _dialogueText;
    [Export] private Button _nextButton;
    [Export] private VBoxContainer _choicesContainer;

    //initializes 
    public override void _Ready()
    {
        _nextButton.Pressed += () => DialogueRunner.Instance.Next();
    }

    //meat and potatoes display text from json to ui element on screen for player view
    public void DisplayDialogue(DialogueNode dNode)
    {
        dNode.Match(
            msg =>
            {
                _nextButton.Show();

                _charPortrait.Texture = Story.Instance.GetCharacterPortait(msg.Speaker);
                _charPortrait.Show();

                _namePlate.Show();
                _namePlate.Text = msg.Alias ?? Story.Instance.GetCharacterName(msg.Speaker); 

                _dialogueText.Text = msg.Msg;
                _dialogueText.Show();

                _choicesContainer.Hide();
            },

            narration =>
            {
                _nextButton.Show();

                _charPortrait.Hide();

                _namePlate.Hide();

                _dialogueText.Text = narration.Msg;
                _dialogueText.Show();

                _choicesContainer.Hide();
            },

            choice =>
            {
                _nextButton.Hide();

                _charPortrait.Texture = Story.Instance.GetCharacterPortait("you");
                _charPortrait.Show();

                _namePlate.Show();
                _namePlate.Text = Story.Instance.GetCharacterName("you");

                _dialogueText.Hide();

                // clean up all choice buttons from their container
                foreach (Node child in _choicesContainer.GetChildren())
                    child.QueueFree();
                // add a bunch of new choice buttons
                foreach (string choiceText in choice.Opts.Keys)
                {
                    var btn = new Button();                    
                    btn.Text = choiceText;
                    btn.Pressed += () => DialogueRunner.Instance.Next(choiceText);
                    _choicesContainer.AddChild(btn);
                }
                _choicesContainer.Show();
            },

            // these should never be displayed
            update => throw new UnreachableException(),
            if_ => throw new UnreachableException()
        );
    }
}
