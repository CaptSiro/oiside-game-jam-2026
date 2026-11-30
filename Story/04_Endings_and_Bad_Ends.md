# Endings & Bad Ends

## Real endings (2)

The final choice at Cell 07 is **gated by Humanity**: "Stay" (Seal) requires **H ≥ 3**. Each ending has **variants** built from flags, so the same two endings play very differently.

### ENDING A: SEAL ("Stay.")
You step into Cell 07 and put your bare hand on the inside panel. The door closes.
`PA/12 OF 12 SUBJECTS CONTAINED. LOCKDOWN LIFTED.`

**Variants (stack in this order):**

| Condition | Scene |
|---|---|
| `MIREK = ALIVE` + `TEAR = SEEN` | Mirek sits outside the glass with his thermos. `Mirek/I'll bring you a tray tomorrow. Proper food. Not that paste./you/Thank you, Mirek./Mirek/Thirty years I never looked. I'll look now.` *(the best ending)* |
| `MIREK = ALIVE` + `TEAR = HIDDEN` | Mirek leaves without a word, then comes back and leaves his flat cap on the hatch. |
| `MIREK` not alive | Silence. The PA repeats the lockdown-lifted message to an empty facility. |
| `FIREMAN = SAVED` (not fed/killed) | He curls up outside your door like a dog. `$/. . . stay . . . I stay . . .` |
| `MOTHER = BLESSED` | Gabi's humming comes through the vents. |
| `MENGELE = SPARED` | The last frame: a note slid under the door. *"Goodnight, Pavel."* |

**Final card:** *"Subject 07 remained in containment. Lockdown lifted at 06:12. All staff evacuated safely."*

### ENDING B: ESCAPE ("Leave.")
You press your palm to the scanner, it clicks *CONTAINED*, and you pull your hand back before the door closes. The lockdown lifts anyway, because the system already counted you.
**Scene cut:** back to the **Chapter 1 lab** (`Game.unity` reused, fires out, morning light). You walk to the **exit doors**, which now open.
The jam's original line plays, and now it lands differently:
`you/finally i can get out of here.` → **Degloved** shot (the existing EndAnimation), but this time it's in daylight.

**Variants:**

| Condition | Scene |
|---|---|
| H ≥ 3 (chose Escape anyway) | Bittersweet. Outside: a quarantine line, and you raise your bare hand as if to wave. Cut to black. |
| H 0–2 | Neutral. You walk past the quarantine trucks. Nobody stops a hazmat suit. |
| H < 0 | Monster. `you/. . . hhhungry . . .` (the Hungry One's line, now yours). Cut to black on a sizzling streetlight. |
| `MIREK = FED` or `MIREK = GIVEN` | The final frame shows Mirek's flat cap on your head. |
| `FIREMAN = SAVED` | He follows you out. Two hazmat silhouettes in the sun. |
| `MOTHER = BLESSED` | Gabi's voice from behind: `$/. . . baby . . . come back . . .` You don't turn around. |

**Final card:** *"Lockdown lifted at 06:12. Subjects contained: 12 of 12. Subjects accounted for: 11."*

---

## Bad Ends

The style follows *Look Outside*: **every bad end is named, numbered and a little bit funny.** Reuse `KilledScreen` with a title and a one-line epitaph. Restart from the **chapter start**. Collected in a "Bad Ends" gallery in the main menu (15 slots, with "???" for locked ones).

| # | Title | Chapter | Trigger | Epitaph |
|---|---|---|---|---|
| 01 | **Thou Shalt Not** | 1 | Lose the fight against the computer | *"It was written."* |
| 02 | **Hardware Failure** | 1 | *Win* the fight against the computer | *"You won. The lab did not."* |
| 03 | **You Thought You Were Strong** | 1 | Lose to the Fireman | *"He was stronger. He was also on fire."* |
| 04 | **Fuel** | 1 | Use Fire on the burning Fireman | *"He just wanted a hug."* |
| 05 | **Did You Like Eren** | 1 | Lose to Gabi | *"She did."* |
| 06 | **Now I See** | 1 | Lose the Mengele shotgun fight | *"He'd been waiting 212 days to aim properly."* |
| 07 | **Conductive** | 2 | Water/Electricity on the flooded shaft before the fuse | *"Rubber boots were in the recipe book."* |
| 08 | **Mirek Had a Flare Gun** | 2 | Weapon on Mirek | *"Thirty years. He was ready."* |
| 09 | **Under Pressure** | 2 | Fire on the steam valve | *"Pop."* |
| 10 | **Raw Deal** | 2 | Raw Plant on the Hungry One, then lose the fight | *"It hates vegetables. So did you, once."* |
| 11 | **Spicy** | 2 | Fire or Electricity fed to the Hungry One | *"It was not hungry for that. It was hungry after that."* |
| 12 | **Whole Sample** | 3 | Raw Flesh into the DNA scanner | *"Sample accepted. All of it."* |
| 13 | **Bad Child** | 3 | Lose to the Mother | *"Mother knows best."* |
| 14 | **Twelve of Twelve** | 3 | Keycard on any open cell other than 07: the door shuts behind you | *"Lockdown lifted. Nobody checked the numbers."* |
| 15 | **Hazmat Unit 3** | 3 | Try to leave Containment Control through the bulkhead with the keycard (the system counts a subject trying to leave) | *"Turret maintenance was the one thing they never skipped."* |

> Bad End 14 is the darkest joke: the lockdown lifts, Mirek walks out free, and you're in the wrong cell forever. It's technically a "good" outcome for everyone else.
