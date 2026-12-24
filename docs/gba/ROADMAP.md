# Game Boy Advance support: roadmap and goalposts

NaviDoctor LC was written for the Legacy Collection. The original Game Boy Advance games keep their saves in a different
format (a 32 KiB SRAM image, sometimes padded to 128 KiB by an emulator), so each game has to be worked out from real saves.
This page says where each game stands and what "done" means.

| Game | Versions | Status | What works |
| --- | --- | --- | --- |
| Mega Man Battle Network | one | recognised | the save is identified and the user is told editing is not supported yet |
| Mega Man Battle Network 2 | one | planned | nothing |
| Mega Man Battle Network 3 | White, Blue | planned | nothing |
| **Mega Man Battle Network 4** | **Red Sun, Blue Moon** | **editable** | zenny, BugFrags, SubChips, chip pack, Library, clear times (SP chip power), folders (view). Blue Moon is checked on real saves; Red Sun is expected to work (same layout in the ROMs) but no Red Sun save has been tried |
| Mega Man Battle Network 5 | Team Protoman, Team Colonel | planned | nothing |
| Mega Man Battle Network 6 | Cybeast Gregar, Cybeast Falzar | planned | nothing |

The status in code is `GbaFamilies` in `src/NaviDoctor/gba/GbaSaves.cs`. A test checks that this table and the code agree.

## Two versions means two games

BN3, BN4, BN5 and BN6 each came in two versions, and a save from one cannot always be told from a save of the other. For each of
them the rule is that **both versions are supported, and each version has its own goalposts**: nothing is "done" for the game
until it is done for both. In practice that means:

* a save that does not say which version it is from is opened with the version left open, and the user can pick (BN4 does this:
  `Bn4Save.GuessVersion` uses chips only one version can have, and the window has a version box);
* things that differ between the versions (item and chip lists, event flags, names) are tables keyed by version, never one list
  that happens to be right for the version that was tested;
* what was not tested on a real save of a version is labelled that way, in the code and in these notes (Red Sun is the example).

## The five goalposts

Every game, and every version of it, has the same five. They are written down as tests that are *pending* until they can be real:
run `NaviDoctor.Tests.exe` and it lists the goalposts that are not reached yet, with what is needed to reach each one
(`src/NaviDoctor.Tests/Goalposts.cs`).

1. **Recognise.** `GbaSaves.Detect` names the game, and for two-version games either tells the versions apart or leaves the choice to the user.
2. **Envelope.** Opening and saving without edits gives back the identical file, and whatever the game uses to check a save
   (encryption, checksum, shift, mirrored copies) is rebuilt correctly after an edit.
3. **Core.** The plain numbers: zenny and the game's other counters, with every copy the game keeps of them.
4. **Chips.** Pack, Library and folders, including the game's anti-tamper bytes, so that edited saves are accepted rather than rejected.
5. **In game.** A file written by NaviDoctor loads in the real game (an emulator is fine) and shows the edit.

When a goalpost is reached: write the real test, add the goalpost to the `Reached` list in `Goalposts.cs` with a note on the
evidence (that takes it off the pending list), and update the table above.

## What is known about each game so far

Only what has been checked is listed. ROM facts come from the game's header and strings; "save" facts come from a real save.

### Mega Man Battle Network (BN1)

* ROM: header code `AREE`, backup type SRAM.
* Save: 32 KiB. The text `ROCKMAN EXE 20010727` sits in the clear at **0x3FC** (checked on a real save), so this save is not
  encrypted the way BN4's is.
* Next: find the checksum (compare two saves with one small difference), then zenny, then the pack. The Legacy Collection layout
  in `save editing documentation/mmbn1_save_editing.txt` is a different file format, but the field order may help.

### Mega Man Battle Network 2 (BN2)

* ROM: header code `AE2E`, SRAM. The ROM contains `ROCKMANEXE2 20011016`.
* Save: not looked at. Where (and whether in the clear) the save keeps that string is unknown.

### Mega Man Battle Network 3 (White and Blue)

* ROM (Blue): header code `A3XE`, SRAM. The ROM contains `ROCKMANEXE3 20021002`.
* White: no ROM or save was available, so nothing is known beyond the game existing. **Blue and White each need their own saves.**
* Save: not looked at.

### Mega Man Battle Network 4 (Red Sun and Blue Moon)

* Done for Blue Moon on real saves. See `save editing documentation/mmbn4_gba_save_editing.txt` for the layout and how each part was checked.
* ROM: Blue Moon `B4BE`, Red Sun `B4WE`. Both contain the same `ROCKMANEXE4 20031022`.
* Red Sun: the same save constants appear the same number of times in both ROMs, the code around them matches, and the chip
  codes and SP attack tables are identical. The remaining goalposts for Red Sun need a real Red Sun save.
* Still to do for BN4 itself: folder editing, programs (Navi Customizer), the Mystery Data table, patch cards, the
  Library/pack "ever obtained" bytes, and the 0x73A0 tournament brackets.

### Mega Man Battle Network 5 (Team Protoman and Team Colonel)

* ROMs: Team Protoman `BRBE`, Team Colonel `BRKE` (US), SRAM. No `ROCKMANEXE` version string was found in either ROM, so
  the way to tell a BN5 save from other games, and the two versions from each other, has to be found another way.
* Save: not looked at.

### Mega Man Battle Network 6 (Cybeast Gregar and Cybeast Falzar)

* ROMs available were the Japanese ones: Falzar `BR6J`, Gregar `BR5J`, 16 MiB, SRAM. No `ROCKMANEXE` string was found. Whether the
  US/EU saves have the same layout is not known.
* Save: not looked at.

## How to take a game forward

1. Get real saves from the game, ideally pairs that differ by one thing (one chip bought, some zenny spent). Keep them out of
   the repository.
2. Work out the envelope first (is it encrypted, where is the checksum), and prove it: open, change nothing, save, and compare bytes.
3. Mirror `Bn4Save`: one class per game that owns the bytes, tables keyed by version, and edits that change only the bytes the game
   itself changes. Test those edits with exact byte lists as `Bn4SaveTests` does.
4. Add the game to `GbaSaves.Detect`, move its entry in `GbaFamilies` up a level, and tick the goalposts that became real.
5. Load a written save in an emulator and look at the change. Only then call it done.

`NaviDoctor.Tests` has an extra test that runs over a folder of real saves when `NAVIDOCTOR_BN4_SAVES` points at one.
