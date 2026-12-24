using System;
using System.IO;
using NaviDoctor.gba;

namespace NaviDoctor.Tests
{
    /// <summary>
    /// Tests against real saves, which are not in the repository. Set NAVIDOCTOR_BN4_SAVES to a folder of BN4 GBA saves
    /// (.srm or .sav) that the game itself wrote and they are run on every one. Without it this prints a note and does nothing.
    /// </summary>
    public static class RealSaveTests
    {
        public static void RunAll()
        {
            string dir = Environment.GetEnvironmentVariable("NAVIDOCTOR_BN4_SAVES");
            Check.Section("Real BN4 saves");
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                Console.WriteLine("  skipped  (set NAVIDOCTOR_BN4_SAVES to a folder of real BN4 GBA saves to run these)");
                return;
            }
            string[] files = Directory.GetFiles(dir);
            Array.Sort(files);
            foreach (string path in files)
            {
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext != ".srm" && ext != ".sav") continue;
                string name = Path.GetFileName(path);
                Check.Run(name, () =>
                {
                    byte[] raw = File.ReadAllBytes(path);
                    var s = Bn4Save.Open(raw);
                    Check.True(s.ChecksumValid, "the checksum matches");
                    byte[] again = s.ToBytes();
                    Check.True(again.Length == raw.Length, "same length");
                    for (int i = 0; i < raw.Length; i++)
                        if (raw[i] != again[i]) throw new Exception("saving without edits changed byte 0x" + i.ToString("X"));
                    Check.True(s.CurrencyCopiesAgree, "zenny and BugFrags copies agree");
                    Check.True(s.ClearTimeCopiesAgree, "the two clear-time arrays agree");
                    var problems = s.FindUnverifiedEntries();
                    Check.True(problems.Count == 0, problems.Count == 0 ? "" : problems[0] + " (+" + (problems.Count - 1) + " more)");
                    Check.True(s.Version != Bn4Version.RedSun, "a save from the Blue Moon ROM is not guessed as Red Sun");
                });
            }
        }
    }
}
