# State, Flags & Systems

This file is the bridge between the story and the code. It describes **what the story needs** from the engine. It is a design proposal only; nothing here has been implemented.

---

## 1. Humanity meter (hidden)

A single integer, starts at **0**, never shown to the player. It gates the **Seal** ending (**H ≥ 3**) and picks the Escape variant.

| Ch | Choice | Kind | Cruel/Violent |
|---|---|---|---|
| 1 | Fireman | save **+1** | kill **−2**, leave to burn **−1** |
| 1 | Gabi | microscope **+1** | kill **−2** |
| 1 | Mengele | water **+1** | glasses→fight **−1**, burn **−2**, bludgeon **−2** |
| 2 | Mirek | free **+1** | abandon **−2** |
| 2 | Steam corridor | electricity **0** | send the Fireman in **−1** |
| 2 | Suit tear | let him see **+1** / patch it **0** | weapon (he flees) **−2** |
| 2 | Hungry One | paste **+1** | raw plant & fight **−1**, feed the Fireman **−3**, feed Mirek **−4** |
| 3 | Mother | gift (Gabi helped) **+1**, gift/doll **0** | kill **−2**, give Mirek **−4** |

- **Max:** +7. **Seal threshold:** 3, so a player can be imperfect (e.g. fight Mengele) and still choose to stay.
- Design rule: **the fast option is always the cruel one.** Kindness costs crafting steps.

## 2. Flags

| Flag | Values | Set in | Read in |
|---|---|---|---|
| `FIREMAN` | SAVED, KILLED, LEFT, SCALDED, FED | Ch1, Ch2 | Ch2 follower, Ch2 helmet, endings |
| `GABI` | HELPED, IGNORED, KILLED | Ch1 | Ch3 Mother version |
| `READ_FILES` | true/false | Ch1 office | Ch3 corridor lines |
| `MENGELE` | SPARED, KILLED_FIGHT, BURNED, BLUDGEONED | Ch1 | Ch3 records room, Seal ending |
| `MIREK` | ALIVE, ABANDONED, FLED, FED, GIVEN | Ch2, Ch3 | Ch2 code source, Ch3 lines, endings |
| `TEAR` | HIDDEN, SEEN | Ch2 | Ch3 reveal, Seal ending |
| `HUNGRY` | FED, KILLED | Ch2 | Recap note |
| `MOTHER` | BLESSED, SOOTHED, KILLED | Ch3 | Endings |
| `BADENDS` | bitmask (persistent, PlayerPrefs) | any | Main menu gallery |

## 3. Chapter recap notes (scene transitions)

A paper note on a black screen between chapters. It's written as Mengele's *observation log about Subject 07*. **The player reads it as a log about themselves without realizing it.** Each line is picked by a flag:

**After Ch1: "Observation Log, Night of Breach"**
- Always: *"Subject wandered the upper lab. Did not seek exits immediately. Crafted tools with remarkable ease."*
- `FIREMAN = SAVED`: *"Rescued S-09 from fire. S-09 has imprinted."* / `KILLED`: *"Destroyed S-09. No hesitation recorded."* / `LEFT`: *"Walked past S-09 three times."*
- `GABI = HELPED`: *"Gave S-03 a gift. Reciprocity observed."* / `KILLED`: *"S-03 terminated."*
- `MENGELE = SPARED`: *"It brought me water. I called it Pavel."* / `KILLED_FIGHT`: *(log ends mid-sentence)* / `BURNED` / `BLUDGEONED`: *(page is scorched / blank)*

**After Ch2: "Maintenance Report: Mirek K."** (if Mirek is alive it's in his handwriting, otherwise it's an auto-generated report)
- `MIREK = ALIVE`: *"Kid got me out of the lift. Kid's not right. Kid's alright."*
- `TEAR = SEEN`: *"Saw the arm. Didn't run. Don't know why."*
- `HUNGRY = FED`: *"Thing in the junction is asleep. Looked almost peaceful."*
- `MIREK = FED`: *(auto-report)* *"Staff count: 0. Subject count: 11 + 1 unknown."*

## 4. Engine features the story needs (for the programmers)

These are **proposals**, listed so the team can scope the work. Everything fits the existing `EntitySO` action architecture.

| Feature | Why | Suggested shape |
|---|---|---|
| **Persistent StoryState** | Flags, Humanity and the unlocked items must survive scene loads | A `DontDestroyOnLoad` singleton or a static class; save the Bad End gallery to `PlayerPrefs` |
| **New ActionTypes** | Data-driven story beats | `SetFlag` (text `KEY=VALUE`), `AddHumanity` (parameter), `BadEnd` (parameter = number), `LoadChapter` (text = scene) |
| **Conditional actions** | Different reactions depending on the past (Mother A/B, Mirek lines) | An optional `requiredFlag` string on `ItemActions`/`Action`, plus an `initialLine` per flag |
| **Spawn-by-flag** | The Fireman's helmet vs the follower, Gabi vs the nameless Mother | A small `FlagConditional` component that enables/disables GameObjects on scene start |
| **Companions as items** ✨ | "Leave the Fireman / Mirek to the Hungry One" with **no new UI** | When a follower joins, unlock a pseudo-item (**"Fireman"**, **"Mirek"**) in the crafting book. Dragging your friend into the Hungry One's window is horrifying in exactly the right way |
| **Follower NPC** | The Fireman and Mirek walk behind you | A simple follow-the-player script with an offset |
| **Two-button choice** | Stay/Leave and the suit-tear moment | Reuse the `KilledScreen` button layout; or handle the suit tear as a "Torn sleeve" entity (Rubber = hide, close the window = seen) |
| **Bad End card** | Named deaths | Extend `KilledScreen` with title + epitaph text and "Restart chapter" |
| **Auto-trigger dialogue** | Cold open, PA lines | A trigger zone that plays a `SayLine` without opening the item window |

**Existing data issues the story depends on:**
- `Resources/Items/Steam.asset` has `itemType: 0` (Water). It must be `Steam` before Ch2 recipes work.
- `GabisPasscode.asset` uses `Office_Passcode`, which is fine, but the name/type mismatch is worth noting.
- Recipe keys are concatenated enum names (see postmortem). The new recipes in Ch2/Ch3 were picked to avoid clashes:
  `Wire+Glass`, `Electricity+Metal`, `Plant+Steam`, `Flesh+Water`, `Flesh+Rubber`.

## 5. Full item list (story order)

| Ch | Base | Crafted | Key / Special |
|---|---|---|---|
| 1 | Earth, Fire, Water | Stone, Metal, Pipe, Wire, Glass, Glasses, Plant, Rubber, Cable, Microscope, Steam | Password, Gabi's Passcode |
| 2 | **Electricity** | **Fuse, Battery, Nutrient Paste** | *Fireman*, *Mirek* (companion pseudo-items) |
| 3 | **Flesh** | **Sample, Doll** | Keycard |

## 6. Asset budget summary

| Chapter | Reused | New sprites (approx.) |
|---|---|---|
| 1 | ~95% (everything) | Hatch, lockdown light, notes, journal cover |
| 2 | Items, computer/door recolours | Tunnel tileset, 5 machines, Mirek, the Hungry One, Fireman follower frames, tape |
| 3 | Degloved, computer, doors, Gabi base | Containment tileset, cells, 2 Mother variants, scanners, 2–3 background subjects, nest props |

Also needed: **music** (the postmortem notes there's none): one loop per chapter plus an ending sting. Ch1 crackling/urgent, Ch2 dripping/industrial hum, Ch3 music box (Gabi's humming as the theme).
