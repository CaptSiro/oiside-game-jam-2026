# Art TODO (ordered by story)

The art that's still missing, in the order to draw it.

**Already done (not listed):** everything Chapter 1 reuses from the jam, Hatch B-2 (`Trapdoor.png`: closed, red/green keypad, open), the start of the Chapter 2 tileset (walls, floor, trim, grate, moss), Degloved, and the Paper/Clue sprites.

**Items don't need icons.** No item asset references a sprite: the crafting book is text only. Notes and recap pages are text on `UI/Paper.png`.

## How it's ordered

- **Levels:** a level is the point in the story where you first see the sprite. Anything seen earlier comes first.
- **Extra dependencies:** a sprite built on another one comes after it. Variants come after their base, recolours after the original, props after the tileset whose palette and perspective they use. Shown as `←`.
- **Within a level:** 🔴 the main path needs it, 🟡 only some choices show it, ⚪ optional flavour.

---

### Level 0: Chapter 1 rework
- [x] 1. 🔴 **Bad End card art** (title + epitaph layout on `KilledScreen`). First reachable in the Fireman fight; every chapter uses it.
- [x] 2. 🔴 **LOCKDOWN red light overlay** for the exit doors (2 frames) ← `Door.png`
- [x] 3. 🟡 **Gabi's office nest:** glassware detail tiles
- [ ] 4. ⚪ **Field Journal cover** (re-skin of the crafting book)
- [ ] 5. 🟡 **Scorched/blank recap page** (Chapter 1→2 recap, when Mengele was burned or bludgeoned) ← `UI/Paper.png`



### Level 1: Chapter 2 hatch landing
- [x] 6. 🔴 **Finish the tunnel tileset:** wet floor, pipe runs, flickering bulb. Every Chapter 2 prop depends on it.
- [x] 7. 🟡 **Fireman follower walk cycle** ← `Firefighter.png`
- [x] 8. 🟡 **Fireman's helmet** prop (when he wasn't saved)
- [x] 9. 🔴 **Cassette tape Clue sprite** ← same footprint as `Paper.png`. Tape 2 is the Hungry One's solution; Tapes 1, 3 and 4 also use it.
- [ ] 10. ⚪ **Bulkhead door** ← recolour of `Door.png`

### Level 2: Generator room
- [x] 11. 🔴 **Steam generator** (off/on) ← tunnel tileset

### Level 3: Flooded lift shaft
- [x] 12. 🔴 **Flooded water tiles** (live/sparking and safe) ← tunnel tileset
- [x] 13. 🔴 **Fusebox** (sparking/fixed) ← recolour of `Computer.png`
- [x] 14. 🔴 **Lift cage** (down/up)
- [x] 15. 🔴 **Mirek idle** (the base for every other Mirek sprite)
- [x] 16. 🟡 **Mirek walk** (follower) ← Mirek idle
- [x] 17. 🟡 **Mirek scared** ← Mirek idle

### Level 4: Mirek's booth (optional room)
- [ ] 18. ⚪ **Radio** (also used for "Kid? . . . Kid?" when you leave him behind)
- [ ] 19. ⚪ **Thermos and fish calendar** (the thermos comes back in the Seal ending)

### Level 5: Steam corridor
- [ ] 20. 🔴 **Steam valve** (venting/closed) and a **steam cloud overlay**
- [ ] 21. 🔴 **Pump panel** ← recolour of `Computer.png` / the fusebox
- [ ] 22. 🟡 **Scalded Fireman** ← follower walk

### Level 6: Suit tear
- [ ] 23. 🟡 **Torn-sleeve player variant** (torn, and patched with Rubber) ← `Player.png`. Also sets up the glove imagery for Chapter 3.
- [ ] 24. 🟡 **Code 0712 scrawled on the wall** (when Mirek ran off)

### Level 7: Outflow junction
- [ ] 25. 🔴 **Hungry One idle** (the base)
- [ ] 26. 🔴 **Hungry One eating → sleeping** (the intended solution) ← idle
- [ ] 27. 🟡 **Hungry One charge** (bullet-hell fight) ← idle
- [ ] 28. ⚪ **Chewed cable bundle and ladder**



### Level 8: Chapter 3 DNA bulkhead
- [ ] 29. 🔴 **Containment tileset:** white panels, hazard stripes, observation glass. Every Chapter 3 prop depends on it.
- [ ] 30. 🔴 **DNA scanner** ← tileset
- [ ] 31. 🟡 **Torn-glove player variant** ← the torn-sleeve variant (23)

### Level 9: Cell corridor
- [ ] 32. 🔴 **Cell doors with number plates and green/red status lights** ← tileset, `Door.png`
- [ ] 33. 🟡 **Background subject base** (one human base, recoloured)
- [ ] 34. ⚪ **Subject 02 rocking** ← base
- [ ] 35. ⚪ **Subject 06 and the hazmat-suit wall drawings** ← base
- [ ] 36. ⚪ **Subject 10 in a hazmat suit two sizes too small** ← base and `Player.png` (a hint, so the most important of the three)

### Level 10: Records room (optional)
- [ ] 37. ⚪ **Mengele's empty desk with the open glasses case** (every route except "spared"). Cabinets and tables reuse existing sprites.

### Level 11: The Nest
- [ ] 38. 🔴 **Nest props:** microscopes, glassware, blankets, toys
- [ ] 39. 🔴 **The Mother, Gabi version** (idle) ← `Gabi.png`. The default route (Gabi helped or ignored).
- [ ] 40. 🔴 **Keycard** (Clue/pickup sprite)
- [ ] 41. 🟡 **Mother fight frames** ← Mother idle
- [ ] 42. 🟡 **Nameless Mother, Subject 05** (idle and fight) ← the Mother and the background subject base. Only when Gabi was killed.

### Level 12: Containment Control
- [ ] 43. 🔴 **Control terminal** ← recolour of `Computer.png`
- [ ] 44. ⚪ **Facility map** on the wall (Cell 07 shown as open)

### Level 13: Cell 07 reveal
- [ ] 45. 🔴 **Hand scanner** ← tileset
- [ ] 46. 🔴 **Cell 07 interior:** cot, desk with an identical Field Journal (← 4), the crayon "Junior Researcher" sign

### Level 14: Endings
- [ ] 47. 🔴 **Escape: Chapter 1 lab in morning light, fires out.** Possibly just a lighting pass; reuses the open exit door frame that already exists.
- [ ] 48. 🔴 **Seal: shot from inside the closed cell** ← Cell 07
- [ ] 49. 🟡 **Mirek sitting with his thermos** (the best ending) ← Mirek idle, 19
- [ ] 50. 🟡 **Mirek's flat cap** prop (left on the hatch in Seal, worn by you in Escape) ← Mirek
- [ ] 51. 🟡 **Fireman curled up outside the door, and two figures in sunlight** ← follower walk
- [ ] 52. 🟡 **Note slid under the door** ("Goodnight, Pavel")
- [ ] 53. ⚪ **Outdoors: quarantine line and trucks, sizzling streetlight, bare-hand wave.** Depends on open question 14 (reuse the lab or build an outdoor scene).

### Level 15: Menu, after the first Bad End
- [ ] 54. ⚪ **Bad End gallery:** 15 slots and a locked "???" slot ← Bad End card (1)

---

## Notes

- **Biggest blockers:** the tunnel tileset (6) and the containment tileset (29). Each blocks everything after it in its chapter.
- **New characters:** Mirek (15) and the Hungry One (25) are the only fully new ones.
- **If Chapter 3 is built first** (default answer to open question 17): move Levels 8–13 ahead of Levels 1–7. Their internal order stays the same; the only links between the blocks are the torn sleeve (31 ← 23) and the tape sprite (9).
- **Not art, but blocks Chapter 2:** `Resources/Items/Steam.asset` still has `itemType: Water`.
