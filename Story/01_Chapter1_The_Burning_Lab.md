# Chapter 1: The Burning Lab

> **Scene:** `Game.unity` (reworked). **Reuses every existing asset.**
> **Goal (believed):** get out through the exit doors.
> **Goal (actual):** get down the maintenance hatch, because the exits are locked down.
> **New element:** none (Earth → Fire → Water, as in the jam).

Dialogue lines use the game's existing format: `speaker/line/speaker/line…`, where `$` = the entity's own name and `you` = the player.

---

## Changes from the jam version

| Jam version | Reworked |
|---|---|
| Password opens the **exit doors** → game ends | Exit doors are **LOCKED DOWN**. Password opens the **maintenance hatch** instead |
| Gabi's office door leads nowhere | Office holds the **subject files** (optional, flag `READ_FILES`) |
| No opening | **Cold open:** wake in rubble, the PA announces the breach |
| Mengele is a standalone encounter | Mengele **sits on the hatch**. You must get past him to finish the chapter |
| Choices have no memory | Each NPC outcome sets a **flag** + **Humanity** delta (see `05_State_Flags_and_Systems.md`) |

## Beat sheet

### 1. Cold open: "Specimen at Large"
- Black screen → fade in on the player lying in rubble next to a fire.
- PA (SayLine, auto-triggered):
  `PA/CONTAINMENT BREACH. SUBJECT AT LARGE. FACILITY LOCKDOWN ENGAGED./you/A subject? They kept *animals* down there?/PA/STAFF: DO NOT APPROACH SUBJECTS. SUBJECTS MAY APPEAR HUMAN.`
- **Paper note** next to the player (Clue): *the crafting book.* Re-skin the jam's "crafting book" as **"Field Journal"**. The first page is in the player's handwriting: *"Day 212. Feeling good. Dr. M says my readings are 'remarkable'."* (Day 212 of a job, or of a trial?)

### 2. Earth → Fire (tutorial, as before)
- Rubble pickup → **Earth**. Earth on a fire → fire out → **Fire** unlocked.
- Keep the joke: Plant/Fire on a fire → renamed **"Dr. Fire"**.

### 3. The Fireman (choice A)
Existing line: `you/Are you okay, i will help you right away./$/. . .`
→ **Rewrite** so the *Fireman* says it (he parrots rescuers), which is the first creepy tell:
`$/Are you okay, i will help you right away./you/...I think that's my line?/$/. . . my line . . .`

| Player does | Result | Flags / Humanity |
|---|---|---|
| Extinguisher (Water/Earth) | Fire out. `$/T-t-thank . . . y-you . . .` He sits and **stares at you**. He doesn't follow yet, but the next time you pass: `$/. . . you . . .` | `FIREMAN = SAVED`, **H +1** |
| Weapon | `$/You thought you were strong.` → bullet-hell fight. Win: he's down | `FIREMAN = KILLED`, **H −2** |
| Lose fight | **BAD END 03: "You Thought You Were Strong"** | |
| Fire | He burns brighter and *laughs*. **BAD END 04: "Fuel"** (he hugs you) | |
| Nothing | He burns out by the end of the chapter (burned-corpse sprite) | `FIREMAN = LEFT`, **H −1** |

### 4. Pipe → the Sink → Water (as before)
- Earth+Earth = Stone, Fire+Stone = Metal, Metal+Metal = Pipe → fix the sink → **Water**.
- Sink flavour line on first look: `you/The water's too murky to see anything. Good. I look awful in this suit anyway.`

### 5. Gabi (choice B)
Existing line: `you/Gabi what, what are you reaching for?/$/. . .`
→ Extend: `$/. . . shiny . . . mine . . ./you/Gabi, it's me. From . . . from the lab?/$/. . . yes . . . from the lab . . .` (she's agreeing, not remembering).

**Clue (existing):** "Gabi's broken microscope", now with a note: *"G. keeps taking the lenses. Third microscope this month. — M."*

| Player does | Result | Flags / Humanity |
|---|---|---|
| **Microscope** (Glasses + Pipe) | She cradles it and hums. Gives **Gabi's office passcode**. `$/. . . pretty . . . for you . . . baby . . .` (first "baby") | `GABI = HELPED`, **H +1** |
| Glass / Glasses | She takes it and wants more: `$/. . . more . . .` (no passcode) | — |
| Weapon | `$/Gabi did you like Eren.` (keep the jam line) → fight. Win: she's dead | `GABI = KILLED`, **H −2** |
| Lose fight | **BAD END 05: "Did You Like Eren"** | |
| Nothing | Chapter ends without her | `GABI = IGNORED` |

### 6. Gabi's office: Subject Files (optional)
- Opened with Gabi's passcode. Inside: filing cabinet (Clue) + her nest of glassware (detail tiles).
- **Files (3 paper notes):**
  1. *"S-03 (G.) — volunteer, lab tech. Responds to bright objects. Nesting behaviour noted."*
  2. *"S-09 — mimicry. Copied the guard's posture for 3 days. Do NOT let it near uniforms."*
  3. *"S-07 — cognition fully retained (!!). Staff-immersion protocol in effect. Believes it is a junior researcher. Suit compliance: excellent. Never let it remove the gloves."*
- Player reaction: `you/Poor thing. Thinks it works here./you/. . . Gloves?`
- Sets `READ_FILES` (no Humanity change). Unlocks extra lines in Ch3.

### 7. The Computer → Password (as before)
- Wire (Fire+Metal) + Rubber (Plant+Stone) = Cable → computer → **Password**.
- Weapon on the computer (keep the joke): `Thou shalt not attack the computer.` → the *computer* fights you.
  - Lose: **BAD END 01: "Thou Shalt Not"**
  - Win: you destroyed the only terminal. **BAD END 02: "Hardware Failure"** (*"You won. The lab did not."*)
- New screen text once fixed: `$/LOCKDOWN ACTIVE. OVERRIDE: CONTAINMENT CONTROL, SUB-LEVEL 2./$/MAINTENANCE ACCESS: HATCH B-2. CODE ISSUED.`

### 8. The Exit Doors: locked
- Password on doors: `$/LOCKDOWN. 11 OF 12 SUBJECTS CONTAINED./you/Eleven out of twelve. So one's still loose. Up here. With me.`
- The doors stay closed for the rest of the game. **They are the Escape ending's final shot** (see Ch3).

### 9. Dr. Mengele on the hatch (choice C, chapter gate)
He sits on hatch B-2 with his shotgun across his knees, blind.
`$/Who's there? Pavel? Is that you, Pavel?/you/Doctor? It's . . . yes. It's me./$/Thank God. Did you see it? The specimen? It came up the stairs. I heard it breathing.`

He won't move: *"Not with that thing out there."* Ways past him:

| Player does | Result | Flags / Humanity |
|---|---|---|
| **Water** (he's parched from the smoke) | `$/Pavel, you're a good boy. Go. Take the tunnels. Find Mirek, the janitor, he knows the way./$/I'll stay. Somebody has to shoot it when it comes back.` He shuffles aside. | `MENGELE = SPARED`, **H +1** |
| **Glasses** (the "helpful" option) | `$/Now I see who you really are.` → **shotgun boss fight** (existing directed + charge attacks). Win: he's dead, hatch is free | `MENGELE = KILLED_FIGHT`, **H −1** |
| Lose fight | **BAD END 06: "Now I See"** | |
| **Fire** | Burned corpse sprite (existing) | `MENGELE = BURNED`, **H −2** |
| Weapon | He's gone (Destroy, existing) | `MENGELE = BLUDGEONED`, **H −2** |

> **Design note:** the Glasses are the item the jam built the whole lab around. Giving them is the *kind* thing to do, and it's the one that gets you shot. This is the chapter's thesis.

### 10. Hatch B-2 → end of chapter
- Password on the hatch → it opens → the player climbs down.
- `you/Maintenance. Find the janitor. Get to Containment Control. Lift the lockdown. Go home./you/. . . Where *is* home, again?`
- → **Recap note** (see `05_State_Flags_and_Systems.md`) → load Chapter 2.

---

## Ch1 assets

**Reused as-is:** Lab tiles, Details, Cabinet, Table, verticalTable, Box, Rubble, Fire (+ extinguished), Sink, Microscope, Computer (all frames), Door (exit + office), Paper, Player, DrMengele (+ glasses), BurnedCorpse, Gabi, Firefighter (all frames), Degloved (moved to Ch3), Projectile, the item set.

**New (small):**
- Hatch B-2 sprite (closed/open), 32×16. A floor hatch with a keypad.
- "LOCKDOWN" red light overlay for the exit doors (2 frames).
- 5–6 paper notes (texts above).
- Field Journal re-skin of the crafting book cover (optional).
