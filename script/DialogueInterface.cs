/*******************************************************************/
/* Filename: DialogueInterface.cs */
/* Author: Jasper Thompson */
/* Creation Date: Decemeber 07, 2026 */
/* Last Modified: Decemeber 07, 2026 */
/* Due Date: Decemeber 14, 2026 */
/* Course: CPSC320-020 */
/* Professor Name: Professor Jacklitsch */
/* Assignment: Project 2: Group Project - A Dialogic Adventure */
/* Purpose: Handles ui dialogue display connected to dialogue nodes */
/*******************************************************************/
using Godot;
using System;

public partial class DialogueInterface : Control
{
    [Export] private TextureRect _charPortrait;
    [Export] private Button _namePlate;
    [Export] private Label _dialogueText;

    private Node2D _key;
    private Node2D _ticket;
    private Node2D _photo;

    //initializes 
    public override void _Ready()
    {
        var dNode = new DialogueNode.MessageNode("arthur", "Hello");

        DisplayItems();
        DisplayDialogue(dNode);

        Story.Instance.StateChanged += (key, value) => DisplayItems();
    }

    //meat and potatoes display text from json to ui element on screen for player view
    public void DisplayDialogue(DialogueNode dNode)
    {
        dNode.Match(
            msg =>
            {
                _charPortrait.Texture = Story.Instance.GetCharacterPortait(msg.Speaker);
                _charPortrait.Show();

                _namePlate.Show();
                _namePlate.Text = msg.Alias ?? Story.Instance.GetCharacterName(msg.Speaker); 

                _dialogueText.Text = msg.Msg;
            },

            narration =>
            {
                _charPortrait.Hide();
                _namePlate.Hide();
                _dialogueText.Text = narration.Msg;
            },

            choice =>
            {
                //handle choices 
            },

            update =>
            {
                //handle updates
            },

            if_ =>
            {
                //if case
            }
        );
    }

    //Display UI box
    public void DisplayItems()
    {
        if (Story.Instance.State["got-key"] == "true")
        {
            _key.Show();
        }
        if (Story.Instance.State["got-ticket"] == "true")
        {
            _ticket.Show();
        }
        if (Story.Instance.State["got-photo"] == "true")
        {
            _photo.Show();
        }
    }
}
