# Implementation Notes

This file records every deviation from, or fix to, the lesson specifications (Lessons 01–10).

## Lesson code listings

- **No deviations.** Every lesson's code listings were applied as written, in order, on branches `lesson-01` … `lesson-10`. Each branch ends with a `Lesson NN: Implemented and Verified` commit made only after `dotnet build` (0 errors) and `dotnet test` (all green) passed and the lesson's manual scenarios were run by piping input into `dotnet run`.
- Lesson 04 says to "retain `using AdventureGame;`" in `Program.cs`. `Program.cs` already declares the file-scoped `namespace AdventureGame;`, so that `using` is redundant and was not added. This changes no behavior.
- Lesson 09 replaced the malformed-USE message. As that lesson instructs, the inherited Grue test assertion was updated from `Use USE followed by an item name.` to `Use USE <object> [ON <target>].`. No test was weakened.
- Lesson 10 retired `PlaceLever` / `FindLever` / `Room.Levers`. As that lesson instructs, `LeverTests.cs` was migrated to `PlaceInteractable` / `FindInteractable` / `Room.Interactables` (and `IList<IInteractable>`). A solution-wide search confirms no callers of the retired members remain.

## GDD gap fix: unlocked, closed door (branch `gdd-gap-unlocked-door`)

**Problem.** GDD **AGB-FR-014** and demonstration checklist **9.1** ("Open an unlocked, closed door without requiring a key and traverse its exit") require an initially unlocked, closed door. Lessons 01–10 only add the locked Iron Door.

**Change.**
- `Program.Main` adds a new lit room, **Cloakroom**, connected to **Entrance WEST**, and attaches `new Door("Wooden Door")` (no key) to that exit with the existing `Room.AttachDoor`. No new classes, and no existing room, item, or connection was moved or renamed.
- New console test `GrueCommandTests.WoodenDoor_UnlockedClosedDoorOpensWithoutKeyAndCanBeTraversed`: the door is closed and blocks movement, `OPEN WOODEN DOOR` opens it without a key, a repeated OPEN reports "already open", and the player walks WEST and back.

**Why WEST, not NORTH.** The guide suggests Entrance NORTH as an example. But Lesson 10's manual verification table uses `GO NORTH` from Entrance as the GDD 9.1 invalid-movement demonstration ("There is no exit NORTH from Entrance."). Using WEST keeps that scenario and every existing test unchanged. The new test also re-asserts the NORTH failure.

**Visible side effect.** Entrance's room display now lists `WEST: Cloakroom` and `WEST door: Wooden Door (closed|open)`. No existing test asserted Entrance's WEST exit.

## Known limitation (not changed): two GDD 9.2 demo items vs. the lesson map

The lesson dungeon's only dark room (Archive) is a dead end with a single exit. So two GDD 9.2 checklist items can't be reproduced literally in the shipped game:

1. *Traverse an available exit other than the actual entry route in unlit darkness.* The rule is implemented (only `GO <ReturnDirection>` is safe), but the Archive has no second exit.
2. *TAKE/USE a dropped, switched-off Lamp in unlit darkness.* Getting a switched-off Lamp onto the Archive floor requires a DROP in darkness, which is itself fatal.

Both rules are implemented and covered by the Grue-precedence code and tests. Adding a second dark exit would mean another map change beyond the lessons and the authorized door gap fix, so I left it out.

## Narrative text changes (after the lessons, by request)

- **Defeat lines.** Both terminal defeat messages now end with an added sentence: `And just like her, you fall to Samsara.`
  - Grue (`Program.Main`): `A Grue devours you. You have been defeated. And just like her, you fall to Samsara.`
  - Goblin (`Goblin.cs`): `The Goblin attacks again. You have been defeated. And just like her, you fall to Samsara.`
  - The original lesson text is kept unchanged at the start of each line, so every existing test assertion still holds without edits. Defeat behavior is unchanged.
- **Gallery description.** The original sentence `A long gallery lined with faded banners.` is kept, followed by a short passage describing two portraits (a princess and a general). This text only appears in the room display (entering the Gallery or LOOK). No test reads the real game's Gallery text; the tests that quote the original sentence build their own test dungeon.
- **Inner Hall one-time event (small feature addition).** A one-time "first visit" message: the silver-spider moment prints only the first time the player enters the Inner Hall, never on later entries or LOOK. It's an event, so repeating it on every LOOK would break the effect.
  - `Room`: new members `SetFirstVisitText(string)`, `HasFirstVisitText`, and `ConsumeFirstVisitText()` (returns the text once, then clears it). Existing members are unchanged.
  - `GoCommand.Execute`: after a successful move and the normal room display, prints the room's first-visit text if the room is lit. A dark first entry doesn't use it up.
  - `Program.Main`: sets the text on Inner Hall. The original description `A quiet hall behind the workshop.` is unchanged.
  - Tests: new `FirstVisitTextTests` (shown once then cleared, blank text rejected, not shown on return or LOOK, dark entry doesn't use it up) and `GrueCommandTests.InnerHall_SpiderMomentAppearsOnlyOnFirstEntry` (full route; the spider text appears exactly once). The suite grew from 99 to 106 tests.
