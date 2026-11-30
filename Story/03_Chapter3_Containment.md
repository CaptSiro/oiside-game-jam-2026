# Chapter 3: Containment

> **Scene:** new (`Ch3_Containment.unity`), plus a short reuse of `Game.unity` for the Escape ending
> **Goal (believed):** reach Containment Control and lift the lockdown.
> **Goal (actual):** return Subject 07 to Cell 07.
> **New element:** **Flesh** (yours)
> **Mood:** clinical white and yellow hazard stripes, observation glass, quiet. No fire, no steam. The lab is calm here, which is the scariest it gets.

---

## Layout

```
[Ladder top / DNA bulkhead] → [Cell corridor 01–12] → [Nest (the Mother)] → [Containment Control]
                                     ↓                                            ↓
                              [Records room] (optional)                     [Cell 07] → ENDING
```

## Beat sheet

### 1. The DNA bulkhead → Flesh
- The bulkhead needs a **biological sample**. The ladder's rusted rim already tore a strip off your glove.
- Interacting with the torn glove: `you/There's . . . something stuck to the rim. Is that mine?/you/It doesn't hurt. Why doesn't it hurt?` → **Flesh** unlocked.
- **Sample** (Flesh + Water) into the scanner → `$/SAMPLE ACCEPTED. WELCOME, SUBJ—` (the screen glitches) `$/WELCOME.`
- Flesh directly into the scanner: it takes a *bigger* sample. **BAD END 12: "Whole Sample"**.
- With Mirek (`MIREK = ALIVE`): `Mirek/That scanner's for the subjects' feeding hatches, kid. Not for staff./you/It must be broken./Mirek/. . . Yeah. Must be.`

### 2. Cell corridor
- 12 cells behind glass, numbered. **11 lights green**, one red: **07**.
- Background subjects through the glass (Clues, short lines):
  - 02 rocks back and forth.
  - 06 has drawn a hazmat suit on the wall over and over.
  - 10 is asleep wearing a hazmat suit two sizes too small. `you/They're dressing them up like us? That's sick.`
- The **PA**: `PA/11 OF 12 SUBJECTS CONTAINED. RETURN SUBJECT 07 TO HOLDING TO LIFT LOCKDOWN./you/Seven. Where have I heard . . .`
- `READ_FILES` set: `you/S-07. The one that thinks it works here./you/. . . It's around here somewhere. Watching me.` (the player's denial at its peak)

### 3. Records room (optional)
- **Tape 4:** `Tape/If anyone hears this: Seven is not dangerous. Seven is kind. Seven asked me what its name was today and I said 'Pavel'. That was my son's name. I don't know why I said that.`
- **Doll** recipe hint (note): *"S-05 responded to a surrogate. Rubber, warm tissue. Do not repeat."*
- Mengele callbacks:
  - `MENGELE = SPARED` → a final note: *"Pavel came back today. He brought me water. If Seven ever reads this: you were the best of us."*
  - Any killed/burned state → his empty desk, the glasses case open. Nothing else.

### 4. The Nest: the Mother (choice H)
She holds the **Control keycard**. Two versions depending on Gabi's fate.

#### A) Gabi as the Mother (`GABI = HELPED` or `IGNORED`)
Her nest is built from microscopes, glassware and blankets. Other subjects' toys are scattered around.
`$/. . . baby . . . baby came home . . ./you/Gabi? It's me. I need that card./$/. . . stay . . . stay with mother . . .`

| Player does | Result | Flags / Humanity |
|---|---|---|
| `GABI = HELPED` + any **gift** (Glass, Glasses, Microscope, Plant) | She remembers the microscope. Gives the keycard and pats your visor. `$/. . . good baby . . . go . . . come back . . .` | `MOTHER = BLESSED`, **H +1** |
| `GABI = IGNORED` + gift | She takes it and needs a second one; then gives the card. | `MOTHER = BLESSED`, H ±0 |
| Weapon | Boss fight (bullet hell, protective spirals). Win: keycard. | `MOTHER = KILLED`, **H −2** |
| Lose fight | **BAD END 13: "Bad Child"** | |

#### B) The nameless Mother, Subject 05 (`GABI = KILLED`)
Hostile from the start: `$/. . . you . . . took . . . one . . . of mine . . ./$/. . . give . . . one . . . back . . .`

| Player does | Result | Flags / Humanity |
|---|---|---|
| **Doll** (Flesh + Rubber): `you/It's warm. It looks a little like me.` | She cradles it. Lets you pass. | `MOTHER = SOOTHED`, H ±0 |
| **Give Mirek** (`MIREK = ALIVE`) | `Mirek/Kid. Kid, no.` She takes him gently. He doesn't fight. | `MIREK = GIVEN`, **H −4** |
| Weapon | Harder boss fight. Win: keycard. | `MOTHER = KILLED`, **H −2** |
| Lose | **BAD END 13: "Bad Child"** | |

### 5. Containment Control
- Computer sprite (reuse). Keycard + code **0712** (from Ch2) → `$/LOCKDOWN OVERRIDE REQUIRES 12 OF 12. CURRENT: 11./$/MISSING: SUBJECT 07. LAST SEEN: CHAPTER— (the screen glitches)/$/LAST SEEN: OBSERVATION. HAZMAT UNIT 3.`
- `you/Hazmat unit three. That's . . . that's stamped on my suit.`
- Wrong code: `$/INCORRECT.` (no death)
- **Facility map** on the wall: Cell 07 is the only door that's open.

### 6. Cell 07: the reveal
- An open cell: a cot, a desk with a **Field Journal** identical to yours, and a little sign reading *"Junior Researcher"* in crayon.
- Hand scanner by the door: `$/PLACE BARE HAND TO CONFIRM CONTAINMENT.`
- `you/Bare hand. Protocol says never take off the gloves./you/. . . Whose protocol?`
- **Degloved** sequence (existing animation, frames 1→3): the glove peels off, revealing the pink, wrong hand.
- `$/PALM RECOGNIZED./$/WELCOME BACK, 07.`
- Mirek, if present and `TEAR = SEEN`: `Mirek/I know, kid. I've known since the pipe.`
- Mirek, if present and `TEAR = HIDDEN`: `Mirek/. . . Oh. Oh, kid.`

### 7. The final choice (see `04_Endings_and_Bad_Ends.md`)
The cell door is now armed. The game presents two options:
- **"Stay."** → **SEAL ending.** Only shown if **Humanity ≥ 3**.
- **"Leave."** → **ESCAPE ending.**

If Humanity < 3, "Stay" is greyed out with the text: *"Your hand won't let go of the door."*

---

## Ch3 recipes

| Result | Recipe | Used for |
|---|---|---|
| **Flesh** (base) | unlocked at the bulkhead | everything below |
| **Sample** | Flesh + Water | DNA bulkhead |
| **Doll** | Flesh + Rubber | nameless Mother (peaceful route) |
| Keycard (not craftable) | from the Mother | Containment Control |

## Ch3 assets

**Reused:** Degloved (the centrepiece), Computer (Control), Paper, Door (cell doors, re-coloured), Cabinet/Table, Player, Gabi base sprite (for the Mother variant).
**New:** containment tileset (white panels, hazard stripes, observation glass), cell doors with number plates and status lights (green/red), the Mother (Gabi variant + nameless variant, idle, fight), nest props, DNA scanner, hand scanner, 3–4 background subject sprites (can be 1–2 bases recoloured), the crayon "Junior Researcher" sign, the keycard item icon.
