# World & Cast

## Premise

**Hollow Pine Research Facility** (working name, see Open Questions) runs a "regenerative medicine" program. In reality it keeps twelve test subjects in a containment wing two levels down. The subjects were people. After treatment they keep the shape of a person and lose almost everything else: memory, language beyond a few words, and any behaviour that isn't instinct.

Subject **07** was the outlier. The treatment took their body like the others but left their mind intact. To keep 07 calm for long-term observation, Dr. Mengele ran a **"staff immersion" protocol**. 07 was put in a hazmat suit, given a lab journal, and told they were a junior researcher in a quarantine zone. 07 believed it. Their notes call it *"suit compliance: excellent."*

## The Night of the Breach

1. A power fault in **Maintenance** cuts the containment wing's door locks for 40 seconds.
2. Several subjects get out. One of them (the Hungry One, Subject 11) chews through a cable bundle upstairs, and the **fire** starts in the main lab.
3. The facility AI triggers a **LOCKDOWN**. The exits stay sealed until Containment Control confirms **12/12 subjects contained**.
4. Staff are evacuated or dead. Only **Dr. Mengele** (glasses lost in the blast, nearly blind) and **Mirek** (the janitor, stuck in a lift cage in Maintenance) are still inside as humans.
5. Subject 07 wakes up in the rubble in their suit, believing they're a researcher caught in the accident.

> The lockdown counter is the story's ticking secret: it reads **11/12** the whole game. The missing one is you.

## Timeline of what the player learns

| When | What the player believes | What's actually true |
|---|---|---|
| Ch1 start | "There was an accident. I need to get out." | You're the subject the alarm is about. |
| Ch1 middle | "The alarm says a specimen is loose. Gabi and the Fireman are sick." | Gabi and the Fireman are escaped subjects, like you. |
| Ch1 end | "Mengele was raving. Lockdown means I go through Maintenance." | Mengele recognized you the moment he could see. |
| Ch2 | "Mirek is a friend. That thing in the tunnel is a monster." | The Hungry One is what you'd be without your mind. |
| Ch3 | "I need Containment Control to lift the lockdown." | Lockdown only lifts when 07 is back in Cell 07. |
| Reveal | *Degloved.* "Welcome back, 07." | |

---

## Cast

### Subject 07: the Player
- **Sprite:** existing `Player.png` (orange hazmat suit, dark visor). Shot-dead frames exist.
- **Voice:** dialogue speaker `you`. Polite, a bit nerdy, rationalizes everything. Never says "I'm hungry" but often notices smells.
- **Running gag/foreshadow:** whenever someone asks to see their face, they have a reason not to ("Protocol." / "The air." / "Later.").
- **Reveal:** `Degloved.png` sequence at the Cell 07 palm scanner.

### Dr. Mengele: Chapter 1 only
- **Sprite:** existing `DrMengele.png` (no-glasses and glasses frames), `BurnedCorpse.png`.
- **Who:** head of the program and the only staff member left upstairs. Lost his glasses in the blast. Has a shotgun. Old, paranoid, sarcastic.
- **The irony that drives Ch1:** he needs to see, and the moment he can, he knows what you are. *"Now I see who you really are."* (existing line).
- **Blind, he thinks you're Pavel**, his dead assistant. He's kind to "Pavel", which makes it worse.
- **After Ch1:** his **cassette tapes** and **notes** narrate Ch2–3 ("Mengele's Log").

### Gabi: Subject 03 (Ch1 → Ch3 as "the Mother")
- **Sprite:** existing `Gabi.png` (green/purple skin, pink hair-clips). A Ch3 Mother variant is needed.
- **Who she was:** a lab technician who volunteered for "a paid trial".
- **Instinct: nesting/hoarding.** In Ch1 she is "reaching for" shiny things (the existing line "Gabi what, what are you reaching for?"). She's been stuffing glassware into her office.
- **Ch1:** give her the **Microscope** (the shiniest thing she's ever seen) and she gives you her office passcode. She hums.
- **Ch3:** if alive she has built a nest in containment and adopted the other subjects. She calls you **"baby"**. She is the most human of them, and the most tragic.
- Keep the jam meme line ("Gabi did you like Eren.") as the pre-fight taunt.

### The Fireman: Subject 09 (Ch1 → Ch2)
- **Sprite:** existing `Firefighter.png` (burning, saved, extinguished frames). Needs a Ch2 "following" walk sprite.
- **Who:** not a firefighter. Subject 09 pulled the gear off a dead fireman, because the instinct to **copy** and **imprint** is strong in him.
- **Ch1:** burning, asking for help ("Are you okay, I will help you right away." is *his* line: he parrots rescuers). Put the fire out → "T-t-thank . . . y-you . . ." and he **imprints on you**.
- **Ch2:** follows you like a dog, carries things, blocks steam with his body. He can be **left for the Hungry One** to open the path, the game's cruellest shortcut.

### Mirek: the janitor, human (Ch2, possibly Ch3)
- **Sprite:** new. Grey overalls, flat cap, mop or wrench, thick glasses (a visual rhyme with Mengele).
- **Who:** 30 years at the facility. *"Never asked what's behind the yellow doors."* Chatty, sarcastic, warm. Calls you **"kid"**.
- **Role:** knows the tunnels and the **Containment Control code**. The game's moral weather vane: how you treat him decides most of the Ch2 swing.
- **Key beat:** sees your suit tear. Whether you hide it or let him see is a defining choice (Ch2).

### The Hungry One: Subject 11 (Ch2)
- **Sprite:** new. Gaunt human shape, too-long jaw, a hospital gown, crouched in the outflow junction.
- **Instinct: appetite.** It started the fire by chewing cables.
- **Mechanic:** **blocks the only route** to containment. **Wrong food = death or a fight.** Unlimited crafting means the challenge is *which* food, not *how much*. The clues are in Mengele's feeding tapes.
- What it really wants, if you're cruel, is something alive: the Fireman or Mirek.

### The Mother: Subject 03 Gabi, or a nameless subject (Ch3)
- **If Gabi survived Ch1:** the Mother is Gabi. Friendly and possessive. Wants gifts, wants you to stay.
- **If Gabi died:** **Subject 05**, a nameless Mother. Hostile. She took Gabi's place in the nest and wants a **child** to replace the one you took from her.
- Holds the **Control keycard** in her nest.

### Other subjects (background, Ch3)
- Subjects 01, 02, 04, 06, 08, 10, 12 are mostly **back in their cells**. They wandered home on instinct, which is the darkly funny reason the count reads 11/12. Seen through cell glass: one rocking, one drawing on the wall, one asleep in a hazmat suit that's too small (a hint).
- They're good **bullet-hell fodder** if the team wants optional fights (see Open Questions).

### Off-screen voices
- **Facility PA / "LOCKDOWN" system:** cold announcements. Speaker name `PA`.
- **Mengele's Log** (tapes in Ch2–3): speaker name `Tape`.
