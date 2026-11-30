# Chapter 2: Maintenance

> **Scene:** new (`Ch2_Maintenance.unity`)
> **Goal (believed):** find Mirek, cross the tunnels, reach the containment wing.
> **New element:** **Electricity** (from the steam generator)
> **Mood:** dark, wet, humming pipes. Green/blue palette against Ch1's orange fire. Steam replaces fire as the environmental hazard.

---

## Layout (4 areas, linear with one side room)

```
[Hatch landing] → [Generator room] → [Flooded lift shaft (Mirek)] → [Steam corridor] → [Outflow junction (Hungry One)] → ladder up → Ch3
                                   ↘ [Mirek's booth] (side room, tapes + notes)
```

## Beat sheet

### 1. Hatch landing
- Dark. The only light is a flickering bulb.
- **Fireman callback** (`FIREMAN = SAVED`): there's a thud behind you. He followed you down the hatch. `$/. . . you . . . go . . . I go . . ./you/Oh. Uh. Okay. Good . . . boy?` He joins as a **follower** NPC.
- `FIREMAN = KILLED / LEFT`: his helmet is on the landing, rolled down the hatch after you. Mirek finds it later.
- **Mengele's Log, tape 1** (Clue):
  `Tape/Day 212. Seven is thriving. Asked me today if it could have a raise. I said yes. God help me, I said yes.`

### 2. Generator room → Electricity
- A **steam generator** (new entity). It needs **Steam** (Water + Fire).
- Steam into the generator → lights come on → **Electricity** unlocked.
- `you/Steam. I knew that thing in my book was good for something.`

> Team note: `Steam.asset` currently has `itemType: Water`. It needs fixing before Steam can be a recipe input or a lock key.

### 3. Flooded lift shaft: Mirek (choice D)
Mirek is stuck in a broken **lift cage** at the bottom of a flooded shaft. A **sparking fusebox** keeps the water live.

`Mirek/Kid! KID! Over here! Don't touch the water, it's live!/you/Are you okay?/Mirek/Thirty years I've worked here. Thirty years, and they never once fixed this lift.`

Puzzle:
1. **Fuse** (Wire + Glass) into the fusebox → water safe. (Using **Water** or **Electricity** on the flooded shaft first: **BAD END 07: "Conductive"**)
2. **Battery** (Electricity + Metal) into the lift → the cage rises → Mirek is free.

| Outcome | Flags / Humanity |
|---|---|
| Free Mirek | `MIREK = ALIVE`, **H +1**. He joins as a follower and tells you the **containment code** later |
| Leave him (walk past the shaft) | `MIREK = ABANDONED`, **H −2**. His radio crackles for the rest of the chapter: `Mirek/Kid? . . . Kid?` |
| Weapon on Mirek | He has a flare gun. **BAD END 08: "Mirek Had a Flare Gun"** |

**Mirek + Fireman together:**
`Mirek/What's wrong with your friend?/you/He's . . . shy./Mirek/He's wearing Kowalski's coat. Kowalski died in '09./$/. . . '09 . . .`

### 4. Mirek's booth (side room, optional)
- Mirek's thermos, a radio, a calendar of fish. **Tape 2**:
  `Tape/Feeding notes. Eleven refuses raw greens. It associates them with the needles. Paste only. Steamed. Never, NEVER, anything warm and moving.`
- This is the **solution clue** for the Hungry One.
- Mirek, if present: `Mirek/Fed the yellow-door folks for years. Shoved trays through a hatch. Never looked. Pay was good.`

### 5. Steam corridor (choice E, Fireman)
A burst valve fills the corridor with scalding steam.
- **Pipe** on the valve (as a wrench) → it slows but won't close: `you/It needs power to the pump.`
- **Electricity** on the pump → corridor clears. *(The intended solution.)*
- `FIREMAN = SAVED`: interacting gives the option of sending him in. He walks into the steam and sits on the vent, blocking it. He survives, mostly (steam-burned sprite). `$/. . . for . . . you . . .` **H −1**, `FIREMAN = SCALDED`.
- **Fire** on the valve: **BAD END 09: "Under Pressure"**.

### 6. The suit tears (choice F, the Mirek moment)
On the ladder bend before the junction, your sleeve catches on a pipe. Only shown if `MIREK = ALIVE`.

`Mirek/Kid. Your sleeve./you/It's fine./Mirek/Kid. That ain't an arm.`

| Choice | Result | Flags / Humanity |
|---|---|---|
| **Rubber** on yourself (patch it, hide it) | `Mirek/. . . Must've been the light. Old eyes.` He keeps trusting you, but he's quieter now | `TEAR = HIDDEN`, H ±0 |
| Do nothing (let him look) | Long pause. `Mirek/Well. Thirty years. Never asked what's behind the yellow doors./Mirek/Guess I'm asking now./you/I don't know, Mirek. I don't know.` | `TEAR = SEEN`, **H +1** (honesty) |
| Weapon | He runs. You find his code scrawled on the wall later, in shaky letters | `MIREK = FLED`, **H −2** |

> If `TEAR = SEEN` and H is high (≥ 3), Mirek stays with you **knowing what you are**. This is the warmest thread in the game and it pays off in the Seal ending.

### 7. Outflow junction: the Hungry One (choice G, the big moral fork)
A gaunt shape in a hospital gown crouches on the only way out, gnawing on a cable bundle.
`$/. . . hhhungry . . ./you/I can get you something. Just . . . move?/$/. . . you . . . smell . . . like home . . .`

Mechanic: it **blocks the path**. The **wrong food kills you or starts a fight.** Crafting is unlimited, so the puzzle is *what*, not *how much*.

| Fed | Result | Flags / Humanity |
|---|---|---|
| **Nutrient Paste** (Plant + Steam), the correct answer from tape 2 | It eats slowly, curls up and sleeps like a child. The path opens. `you/. . . It just wanted dinner.` | `HUNGRY = FED`, **H +1** |
| Raw **Plant** | It screams ("the needles") → bullet-hell fight (charge attacks). Win: path opens. | `HUNGRY = KILLED`, **H −1** |
| Lose that fight | **BAD END 10: "Raw Deal"** | |
| **Fire** or **Electricity** | **BAD END 11: "Spicy"** | |
| **Leave the Fireman** (interact option when he's following) | It turns away from you, toward him. You don't watch. The path opens. | `FIREMAN = FED`, **H −3** |
| **Leave Mirek** (option when he's following) | `Mirek/Kid? Kid, what are you — KID!` The path opens. | `MIREK = FED`, **H −4** |

> **Design note:** the cruel options are *faster* (no crafting, no tape). The game should never say they're wrong. The meter remembers.

### 8. Ladder up → end of chapter
- `MIREK = ALIVE`: `Mirek/Containment's up there. Code's 0-7-1-2. Don't ask me why, the doc picked it./you/0712./Mirek/Probably his birthday. Sentimental old bastard.` (The code is **07** + **12**: you, out of twelve.)
- `MIREK = FLED`: the same code is scrawled on the wall.
- `MIREK = ABANDONED / FED`: **Tape 3** gives it instead: `Tape/Override code 0712. Seven's number, then the count. Petty of me.`
- → **Recap note** → Chapter 3.

---

## Ch2 recipes

| Result | Recipe | Used for |
|---|---|---|
| **Electricity** (base) | unlocked by Steam → generator | pumps, lift, cruel shortcuts |
| **Fuse** | Wire + Glass | fusebox (de-electrifies the water) |
| **Battery** | Electricity + Metal | lift cage |
| **Nutrient Paste** | Plant + Steam | the Hungry One (correct) |

(All four input pairs are new and don't clash with the existing recipe keys.)

## Ch2 assets

**Reused:** Pipe, Cable, Rubber, Steam and Water items; Computer sprite as the fusebox/pump panel (re-colour); Paper notes; Door sprite (re-coloured as bulkhead); Rubble.
**New:** tunnel tileset (walls, wet floor, pipes, grates), steam generator (off/on), fusebox (sparking/fixed), lift cage (down/up), steam valve (venting/closed), Mirek (idle, walk, scared), the Hungry One (idle, eating, sleeping, charge), Fireman follower walk + scalded frames, cassette tape Clue sprite, radio.
