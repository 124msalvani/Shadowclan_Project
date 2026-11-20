# Terminus
*by Team Shadowclan*

Table of contents:
- [Filesystem Layout](#filesystem-layout)
- [JSON Documentation](#json-documentation)
  - [JSON Types](#json-types)
    - [DialogueNode](#dialoguenode)
    - [MessageNode](#messagenode)
    - [NarrationNode](#narrationnode)
    - [ChoiceNode](#choicenode)
    - [UpdateNode](#updatenode)
    - [IfNode](#ifnode)
  - [JSON Files](#json-files)
    - [profile.json](#profilejson)
    - [dialogue.json](#dialoguejson)
    - [item.json](#itemjson)
    - [story.json](#storyjson)

# Filesystem Layout
```sh
.
├── scene          # .tscn files
├── script         # .cs source code
└── resource/      # game assets
    ├── story.json     # story state initializer
    ├── character/
    │   ├── bob/
    │   │   ├── portrait.png   # character portrait used in speech
    │   │   ├── profile.json   # information about the character (might fold into dialogue.json)
    │   │   └── dialogue.json  # character's dialogue array
    │   └── alice/
    │       └── ...
    ├── item/
    │   └── doohickey/
    │       ├── portrait.png  # image of the item
    │       └── item.json     # information about the item (pickup text, description)
    └── graphic/              # sprites,etc. that don't need to be loaded in by code
        ├── cabin-1-background.png
        ├── door.png
        └── ...
```
*(Layout made with [tree.nathanfriend.com](https://tree.nathanfriend.com))*


# JSON Documentation

## JSON Types

### DialogueNode

`DialogueNode` is a [tagged union](https://en.wikipedia.org/wiki/Tagged_union) of several different types of dialogue nodes. Which fields a `DialogueNode` will have is dependent on the value of its `Type` field. **Dialogue Nodes are the primary building block of the story.**

```ts
type DialogueNode
    = MessageNode
    | NarrationNode
    | ChoiceNode
    | UpdateNode
    | IfNode ;
```

### MessageNode

`MessageNode` represents a single dialogue box in which a character is speaking.

*Definition:*
```ts
type MessageNode =
{
    Type: "msg",
    Spkr: string,   // Character ID of the person saying the message.
    Alias?: string, // [OPTIONAL] If this field is present, display
                    // this instead of the character's name.
    Msg: string     // BBCode* content of the message.
}
```
\* See [Godot documentation for BBcode](https://docs.godotengine.org/en/stable/tutorials/ui/bbcode_in_richtextlabel.html)

*Example:*
```json
{
    "type": "msg",
    "spkr": "arthur",
    "alias": "Old Man",
    "msg": "Ah, you're finally awake. I was beginning to wonder if you'd sleep through the entire journey."
}
```

### NarrationNode

`NarrationNode` is very similar to a `MessageNode` but has no speaker.

*Definition:*
```ts
type NarrationNode =
{
    Type: "narration",
    Msg: string        // BBCode content of the message.
}
```

*Example:*
```json
{
    "type": "narration",
    "msg": "You feeal uneasy..."
}
```

### ChoiceNode

`ChoiceNode` represents a dialogue choice, and the resulting dialogue for each choice.
Its most important field is `Opts`, which is a dictionary of dialogue options to their resulting dialogue sequences.

*Definition:*
```ts
type ChoiceNode =
{
    Type: "choice",
    Opts: { // Dictionary of possible choices, each with an array containing the result.
        [Option: string]: DialogueNode[]
    }
}
```

*Example:*
```json
{
    "type": "choice",
    "opts": {
        "Why yes, I would love to do that for you": [
            {
                /* ... */
            },
            {
                /* ... */
            }
        ],
        "No way in hell. Find someone else for the job.": [
            {
                /* ... */
            },
            {
                /* ... */
            }
        ]
    }
}
```

### UpdateNode

`UpdateNode` sets a key's value in the global story state dictionary.

*Definition:*
```ts
type UpdateNode =
{
    Type: "update",
    Key: string,  // Key to set.
    Value: string // Value to set the key to. Always a string, even if true/false.
}
```

*Example:*
```json
{
    "type": "update",
    "key": "talked-to-creature",
    "value": "true"
}
```
Note that every character in the game has a corresponding "`<character name>-state`" story state dictionary entry. Changing this will change which dialogue sequence is triggered the next time the player talks to them.

*Example:*
`res://resource/character/bob/dialogue.json`
```json
{
    // this will run the first time you talk to Bob:
    "first-meeting": [
        {
            /* ... */
        },
        {
            "type": "update",
            "key": "bob-state",
            "value": "already-met"
        }
    ],
    // this will run the next time you talk to him, since you set his state in the UpdateNode.
    "already-met": [
        {
            /* ... */
        },
    ]
}
```

### IfNode

The `IfNode` is used to conditionally run `DialogueNode`s.

*Definition:*
```ts
type IfNode =
{
    Type: "if",
    Key: string           // Key to check.
    Value: string         // Value that the key must equal in order for the condition to run.
    Then:  DialogueNode[] // Dialogue sequence to run if the condition is true.
    Else?: DialogueNode[] // [OPTIONAL] Dialogue sequence to run if the condition is false.
}
```

*Example:*
```json
{
    "type": "if",
    "key": "bob-state",
    "value": "already-met",
    "then": [
        {
            "type": "msg",
            "spkr": "alice",
            "msg": "So you talked to Bob?"
        },
        {
            /* ... */
        }
    ],
    "else": [
        {
            "type": "msg",
            "spkr": "alice",
            "msg": "I can't help you. Go ask Bob."
        }
    ]
}
```

Note that every item in the game has a corresponding "`got-<item name>`" story state dictionary entry, which will be set to `"true"` if the player has the item, and `"false"` if they do not. **Important: That's a string equal to true or false, not a boolean.** Use this to check if a player has an item.

*Example:*
```json
{
    "type": "if",
    "key": "got-ticket",
    "value": "true",
    "then": [
        {
            /* ... */
            "msg": "You're welcome aboard, sonny!"
        }
    ],
    "else": [
        {
            /* ... */
            "msg": "No ticket? Get out of my sight!"
        }
    ]
}
```

## JSON Files

Each character has a `profile.json` and a `dialogue.json`.
Each item has an `item.json`.
The game has a `story.json` file which enumerates starting values for the story state dictionary.

### `profile.json`

*Definition:*
```ts
type CharacterProfile =
{
    Name: string, // Full name to display in the dialogue box.
    InitialState: string // Character's initial story state.
}
```

*Example:* <br/>
`res://resource/character/bob/profile.json`
```json
{
    "name": "bob",
    "initial-state": "first-greeting"
}
```

### `dialogue.json`

*Definition:*
```ts
type CharacterDialogue = {
    [CharacterState: string]: DialogueNode[] // Mapping of different character-state values to dialogue sequences.
}
```

*Example:* <br/>
`res://resource/character/bob/dialogue.json`
```json
{
    "first-greeting": [
        {
            /* ... */
        },
        {
            /* ... */
        }
    ],
    "already-met": [
        {
            /* ... */
        },
        {
            /* ... */
        }
    ],
    "offended": [
        {
            /* ... */
        }
    ],
    "pleased": [
        {
            /* ... */
        }
    ]
}
```

### `item.json`

*Definition:*
```ts
type Item =
{
    Name: string,          // Item name to display.
    Desc: string,          // Item description to show when mousing over in inventory.
    Pickup: DialogueNode[] // Dialogue to display when picking up the item.
}
```

*Example:* <br/>
`res://resource/item/doohickey/item.json`
```json
{
    "name": "Doohickey",
    "desc": "Some kind of... It's hard to tell, honestly.",
    "pickup": [
        {
            "type": "narration",
            "msg": "Laying on the seat is some kind of... Well, it's sort of..."
        },
        {
            "type": "narration",
            "msg": "You're not sure what it is, but you pick it up."
        }
    ]
}
```

### `story.json`

*Definition:*
```ts
type StoryInitialization =
{
    [Key: string]: string // Key-value map used to initialize the story state dictionary.
}
```

*Example:* <br/>
`res://resource/story.json`
```json
{
    "stones": "unturned",
    "ducks": "in-a-row",
    "days-left-to-build-rome": "1",
}
```
