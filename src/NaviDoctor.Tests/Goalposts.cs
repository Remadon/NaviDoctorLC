using NaviDoctor.gba;
using NaviDoctor.models;

namespace NaviDoctor.Tests
{
    /// <summary>
    /// The finish line for GBA support, as tests that cannot be run yet. Every game, and EVERY VERSION of a game that came in two,
    /// has the same five goalposts. Reaching one means writing the real test, deleting its line from the "not reached" table below
    /// and ticking it in docs/gba/ROADMAP.md.
    ///
    ///   Recognise  GbaSaves.Detect names the game and, for two-version games, either tells the versions apart or asks the user.
    ///   Envelope   Opening and saving without edits gives back the identical file; the checksum or other integrity data is rebuilt.
    ///   Core       The basic numbers: zenny and the game's other plain counters.
    ///   Chips      Pack, Library and folders, including whatever the game uses to notice tampering.
    ///   In game    A file written by NaviDoctor loads in the real game (an emulator is fine) and shows the edit.
    /// </summary>
    public static class Goalposts
    {
        public const string Recognise = "Recognise", Envelope = "Envelope", Core = "Core", Chips = "Chips", InGame = "In game";
        static readonly string[] Milestones = { Recognise, Envelope, Core, Chips, InGame };

        // Goalposts that have been reached, with the evidence. Everything else is printed as pending.
        static readonly string[] Reached =
        {
            "BN1|MegaManBattleNetwork|Recognise",                     // the version string in the clear at 0x3FC of a real save
            "BN4|MegaManBattleNetwork4BlueMoon|Recognise",
            "BN4|MegaManBattleNetwork4BlueMoon|Envelope",             // checked on dozens of real saves (see RealSaveTests)
            "BN4|MegaManBattleNetwork4BlueMoon|Core",                 // zenny and BugFrags with their second copies
            "BN4|MegaManBattleNetwork4BlueMoon|Chips",                // pack + Library + check bytes + SubChips; same bytes the game itself writes
            "BN4|MegaManBattleNetwork4BlueMoon|In game",              // chips written this way were accepted by the game in an emulator
        };

        // What is missing for a goalpost, per game (the first thing anyone would need to get going).
        static string Needs(GbaFamily family, string milestone)
        {
            string saves = family.HasTwoVersions ? "a real save of this version" : "a real save";
            if (family == GbaFamilies.BN4) saves = "a real Red Sun save (the ROMs say the layout is shared, but nothing has been tried)";
            switch (milestone)
            {
                case Recognise:
                    return family == GbaFamilies.BN4
                        ? saves + " to confirm that the Navi chip rule (Bn4Save.GuessVersion) really picks Red Sun"
                        : saves + " to find where the game keeps its version string or another marker"
                          + (family.HasTwoVersions ? ", and a rule that tells the two versions apart" : "");
                case Envelope: return saves + " to work out the encryption and checksum, and to prove that a no-change save is identical";
                case Core: return saves + " saved before and after spending or earning zenny, to find the counters and their copies";
                case Chips: return saves + " saved before and after adding chips, to find the pack, Library and folders and their integrity data";
                default: return "an emulator run (RetroArch with mGBA works) loading a NaviDoctor-written file of this version";
            }
        }

        public static void RunAll()
        {
            foreach (GbaFamily family in GbaFamilies.All)
            {
                string tag = Tag(family);
                foreach (GameTitle.Title version in family.Versions)
                    foreach (string milestone in Milestones)
                    {
                        string key = tag + "|" + version + "|" + milestone;
                        if (System.Array.IndexOf(Reached, key) >= 0) continue;
                        Check.Goalpost(family.Name + " / " + VersionName(version) + " / " + milestone, Needs(family, milestone));
                    }
            }
        }

        static string Tag(GbaFamily f)
        {
            if (f == GbaFamilies.BN1) return "BN1";
            if (f == GbaFamilies.BN2) return "BN2";
            if (f == GbaFamilies.BN3) return "BN3";
            if (f == GbaFamilies.BN4) return "BN4";
            if (f == GbaFamilies.BN5) return "BN5";
            return "BN6";
        }

        static string VersionName(GameTitle.Title v)
        {
            string s = v.ToString();
            int colon = s.LastIndexOfAny(new[] { '1', '2', '3', '4', '5', '6' });
            return colon >= 0 && colon + 1 < s.Length ? s.Substring(colon + 1) : "(only version)";
        }
    }
}
