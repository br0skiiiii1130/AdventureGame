# Adventure Game

A text-based dungeon adventure written in C# for the COMP2400 capstone. You start in the lit Entrance of a small dungeon and must recover the Treasure. Along the way you light a Lamp to survive a dark Archive where a Grue lurks, find the Iron Key to unlock the Iron Door, pull a Lever to open a hidden passage, heal with a Potion, defeat the Goblin guarding the Inner Hall with a Weapon, and finally unlock the Treasure Chest with its own Chest Key. Taking the Treasure wins the game. Being defeated by the Grue or the Goblin, or typing `QUIT`, ends it.

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) (developed and verified with **10.0.404**). Check with `dotnet --version`.
- Git

## Clone, build, test, run

```powershell
git clone https://github.com/br0skiiiii1130/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

`dotnet build` should report 0 errors, and `dotnet test` should report 106 passing tests.

## Commands

Commands are case-insensitive. Object names may be several words long (for example `OPEN TREASURE CHEST`).

| Command | Effect |
| --- | --- |
| `GO <direction>` | Move `NORTH`, `SOUTH`, `EAST` or `WEST` through an available exit. |
| `LOOK` | Show the current room (if it is lit). |
| `TAKE <item name>` | Pick up an item in the room. |
| `DROP <item name>` | Drop a carried item into the room. |
| `INVENTORY` | List carried items. |
| `USE <item name> [ON <target>]` | Use a carried item: Lamp (toggle light), Potion (heal when Wounded), Weapon (`USE WEAPON ON GOBLIN`). |
| `OPEN <object name>` | Open a door or the Treasure Chest (locked objects need their key). |
| `INTERACT <object name>` | Interact with a mechanism such as the Lever. |
| `QUIT` | Leave the game. |

## Winning path

```text
GO EAST, TAKE LAMP, USE LAMP, GO NORTH, TAKE IRON KEY, GO SOUTH, OPEN IRON DOOR,
GO EAST, TAKE WEAPON, INTERACT LEVER, GO NORTH, GO EAST, TAKE POTION, USE POTION,
USE WEAPON ON GOBLIN, GO EAST, OPEN TREASURE CHEST, TAKE CHEST KEY,
OPEN TREASURE CHEST, LOOK, TAKE TREASURE
```

The last command prints `You recovered the Treasure. Victory!`

## Repository layout

| Path | Contents |
| --- | --- |
| `AdventureGame.slnx` | Solution |
| `src/AdventureGame/` | Game project (console app) |
| `tests/AdventureGame.Tests/` | xUnit test project |
| `RTM.MD` | GDD requirement traceability matrix |
| `docs/IMPLEMENTATION_NOTES.md` | Deviations from the lesson specifications |

The history contains one `Lesson NN: Implemented and Verified` commit per lesson (01–10), followed by a GDD gap-fix commit and the final documentation commit.
