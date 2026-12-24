using System;
using System.Collections.Generic;
using NaviDoctor.gba;

namespace NaviDoctor.Tests
{
    public static class Bn4SaveTests
    {
        const int CannonId = 1;          // codes A B C *
        static readonly int[] Shifts = { 0, 0xF8, 0x1C0 };
        static readonly byte[] Keys = { 0x00, 0x5A, 0xFF };

        public static void RunAll()
        {
            Check.Section("BN4 envelope");
            Check.Run("a made-up save opens, with a valid checksum, for several shifts and keys", () =>
            {
                foreach (int shift in Shifts)
                    foreach (byte key in Keys)
                    {
                        var s = Bn4Save.Open(Bn4Fixture.Build(shift, key));
                        Check.Equal(shift, s.Shift, "shift");
                        Check.True(s.ChecksumValid, "checksum valid (shift " + shift + ", key " + key + ")");
                        Check.Equal(1000u, s.Zenny, "zenny");
                        Check.Equal(12u, s.BugFrags, "BugFrags");
                        Check.True(s.CurrencyCopiesAgree, "currency copies agree");
                        Check.True(s.ClearTimeCopiesAgree, "clear time copies agree");
                    }
            });
            Check.Run("saving without edits gives back the same file, byte for byte", () =>
            {
                foreach (int shift in Shifts)
                    foreach (byte key in Keys)
                    {
                        byte[] raw = Bn4Fixture.Build(shift, key);
                        Check.True(Bn4Save.Open(raw).ToBytes().SequenceEqual(raw), "round trip (shift " + shift + ", key " + key + ")");
                    }
            });
            Check.Run("bytes after 0x73D2 are never touched", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                var s = Bn4Save.Open(raw);
                s.Zenny = 5;
                byte[] after = s.ToBytes();
                for (int i = Bn4Fixture.PlainTail; i < raw.Length; i++) Check.Equal(raw[i], after[i], "byte " + i.ToString("X"));
            });
            Check.Run("the 128 KiB file an emulator writes opens, and its padding comes back untouched", () =>
            {
                byte[] raw = Bn4Fixture.Build(padded: true);
                Check.Equal(0x20000, raw.Length, "fixture size");
                var s = Bn4Save.Open(raw);
                Check.True(s.ChecksumValid, "checksum valid");
                Check.True(s.ToBytes().SequenceEqual(raw), "round trip");
                s.Zenny = 7;
                byte[] after = s.ToBytes();
                Check.Equal(0x20000, after.Length, "still 128 KiB");
                for (int i = 0x8000; i < after.Length; i++) Check.Equal((byte)0xFF, after[i], "padding byte " + i.ToString("X"));
            });
            Check.Run("a damaged checksum is reported, and fixed by saving", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                raw[0x2208 + 0xF8 - 0x20] ^= 0x01;
                var s = Bn4Save.Open(raw);
                Check.True(!s.ChecksumValid, "damage noticed");
                Check.True(Bn4Save.Open(s.ToBytes()).ChecksumValid, "saving rewrites the checksum");
            });
            Check.Run("files that are not BN4 saves are refused", () =>
            {
                Bn4Save s; string why;
                Check.True(!Bn4Save.TryOpen(new byte[100], out s, out why), "wrong size");
                Check.True(!Bn4Save.TryOpen(new byte[0x10000], out s, out why), "64 KiB is not a size seen for this game");
                Check.True(!Bn4Save.TryOpen(new byte[Bn4Fixture.Size], out s, out why), "all zeros");
                byte[] raw = Bn4Fixture.Build();
                raw[0x2208 + 0xF8 + 3] ^= 0x10;
                Check.True(!Bn4Save.TryOpen(raw, out s, out why), "version string damaged");
                Check.True(why != null && why.Length > 0, "a reason is given");
                Check.True(!Bn4Save.TryOpen(null, out s, out why), "null");
            });

            Check.Section("BN4 edits change exactly the bytes the game changes");
            Check.Run("zenny: the value, its second copy and the checksum", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                var s = Bn4Save.Open(raw);
                s.Zenny = 1234567;
                byte[] after = s.ToBytes();
                int z = 0x2208 + 0xF8 - 0x64, m = 0x5D04 + 0xF8;     // 1000 -> 1234567 changes the low three bytes of each copy
                var expect = new List<int> { z, z + 1, z + 2, m, m + 1, m + 2 };
                AddChecksum(expect, raw, after);
                Check.ChangedExactly(raw, after, expect, "zenny edit");
                var again = Bn4Save.Open(after);
                Check.Equal(1234567u, again.Zenny, "zenny reads back");
                Check.True(again.CurrencyCopiesAgree && again.ChecksumValid, "copies agree, checksum valid");
            });
            Check.Run("zenny and BugFrags refuse values the game cannot hold", () =>
            {
                var s = Bn4Save.Open(Bn4Fixture.Build());
                Check.Throws<ArgumentOutOfRangeException>(() => s.Zenny = 10000000, "zenny over 9,999,999");
                Check.Throws<ArgumentOutOfRangeException>(() => s.BugFrags = 10000, "BugFrags over 9,999");
                s.Zenny = 9999999; s.BugFrags = 9999;
                Check.True(s.CurrencyCopiesAgree, "maximums are fine");
            });
            Check.Run("adding a chip: count, stamp, counter, Library bit and check byte, nothing else", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                byte[] plainBefore = Bn4Fixture.Plain(raw);
                var s = Bn4Save.Open(raw);
                s.SetPackCount(CannonId, 0, 1);
                byte[] after = s.ToBytes();
                byte[] plain = Bn4Fixture.Plain(after);
                int t = 0x2208 + 0xF8, entry = t + 0x4DC + 12 * CannonId;
                Check.Equal((byte)1, plain[entry], "quantity of Cannon A");
                Check.Equal((byte)0x34, plain[entry + 4], "stamp low byte = the counter before");
                Check.Equal((byte)0x12, plain[entry + 5], "stamp high byte");
                Check.Equal((byte)0x33, plain[0x73D0], "counter went down by one");
                Check.True((plain[t + 0x318] & 0x40) != 0, "Library bit for chip 1 (second bit of the first byte)");
                Check.Equal((byte)(plainBefore[0x670 + CannonId] ^ 0x47), plain[0x58FC + 0xF8 + CannonId], "Library check byte");
                var expect = new List<int> { entry, entry + 4, entry + 5, 0x73D0, t + 0x318, 0x58FC + 0xF8 + CannonId };
                AddChecksum(expect, raw, after);
                Check.ChangedExactly(raw, after, expect, "adding Cannon A");
                var again = Bn4Save.Open(after);
                Check.True(again.ChecksumValid, "checksum valid");
                Check.Equal(0, again.FindUnverifiedEntries().Count, "no unverified entries");
                var items = again.PackItems();
                Check.Equal(1, items.Count, "one pack entry");
                Check.Equal('A', items[0].Code, "its code");
            });
            Check.Run("adding the same chip again stamps it as newest again", () =>
            {
                var s = Bn4Save.Open(Bn4Fixture.Build());
                s.SetPackCount(CannonId, 0, 1);
                s.SetPackCount(CannonId, 2, 5);      // code C
                s.SetPackCount(CannonId, 0, 2);
                var items = s.PackItems();
                Check.Equal(2, items.Count, "two codes");
                Check.Equal(2, items[0].Count, "A now 2");
                Check.Equal(5, items[1].Count, "C is 5");
                Check.True(s.InLibrary(CannonId), "in the Library");
            });
            Check.Run("the * code and unknown codes", () =>
            {
                int slot;
                Check.True(Bn4Save.TryFindSlot(CannonId, '*', out slot) && slot == 3, "Cannon * is slot 3");
                Check.True(!Bn4Save.TryFindSlot(CannonId, 'Z', out slot), "Cannon has no Z");
                var s = Bn4Save.Open(Bn4Fixture.Build());
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetPackCount(CannonId, 4, 1), "a fifth slot");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetPackCount(0, 0, 1), "chip 0 does not exist");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetPackCount(CannonId, 0, 100), "more than 99");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetPackCount(Bn4Data.ChipCount, 0, 1), "a chip past the last one");
            });
            Check.Run("taking the last copy out clears the entry but leaves the Library alone", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                var s = Bn4Save.Open(raw);
                s.SetPackCount(CannonId, 0, 3);
                s.SetPackCount(CannonId, 0, 0);
                Check.Equal(0, s.PackItems().Count, "pack empty again");
                int t = 0x2208 + 0xF8, entry = t + 0x4DC + 12 * CannonId;
                byte[] plain = Bn4Fixture.Plain(s.ToBytes());
                for (int i = 0; i < 12; i++) Check.Equal((byte)0, plain[entry + i], "pack entry byte " + i);
                Check.True(s.InLibrary(CannonId), "still registered");
            });
            Check.Run("Library: adding then removing restores the original bytes", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                var s = Bn4Save.Open(raw);
                s.SetInLibrary(20, true);
                Check.True(s.InLibrary(20), "added");
                s.SetInLibrary(20, false);
                Check.True(!s.InLibrary(20), "removed");
                Check.True(s.ToBytes().SequenceEqual(raw), "file is exactly as before");
            });
            Check.Run("SubChips: quantity and check byte", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                var s = Bn4Save.Open(raw);
                s.SetSubChip(1, 8);
                byte[] after = s.ToBytes();
                byte[] plain = Bn4Fixture.Plain(after), before = Bn4Fixture.Plain(raw);
                int t = 0x2208 + 0xF8;
                Check.Equal((byte)8, plain[t + 0x1490 + 1], "FullEnrg");
                Check.Equal((byte)(before[0x240 + 177] ^ 0x71), plain[0x5768 + 0xF8 + 177], "check byte");
                var expect = new List<int> { t + 0x1490 + 1, 0x5768 + 0xF8 + 177 };
                AddChecksum(expect, raw, after);
                Check.ChangedExactly(raw, after, expect, "SubChip edit");
                Check.Equal(8, Bn4Save.Open(after).SubChip(1), "reads back");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetSubChip(6, 1), "a seventh SubChip");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetSubChip(0, 100), "over 99");
            });
            Check.Run("clear times go to both copies", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                var s = Bn4Save.Open(raw);
                Check.Equal(0xFFFF, s.ClearFrames(7), "none to begin with");
                s.SetClearFrames(7, 759);
                byte[] after = s.ToBytes();
                var expect = new List<int> { 0x1610 + 14, 0x1610 + 15, 0x7230 + 14, 0x7230 + 15 };
                AddChecksum(expect, raw, after);
                Check.ChangedExactly(raw, after, expect, "clear time edit");
                var again = Bn4Save.Open(after);
                Check.Equal(759, again.ClearFrames(7), "reads back");
                Check.True(again.ClearTimeCopiesAgree, "copies agree");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetClearFrames(22, 600), "a 23rd record");
                Check.Throws<ArgumentOutOfRangeException>(() => s.SetClearFrames(0, 0), "zero frames");
            });
            Check.Run("folders can be read", () =>
            {
                byte[] raw = Bn4Fixture.Build();
                int t = 0x2208 + 0xF8;
                // folder 2, slot 5 = chip 41 with code 'D' (3): id | code << 9
                int v = 41 | (3 << 9);
                raw[t + 0x424 + 2 * (1 * 30 + 5)] = (byte)(v ^ 0x5A);
                raw[t + 0x424 + 2 * (1 * 30 + 5) + 1] = (byte)((v >> 8) ^ 0x5A);
                var slot = Bn4Save.Open(raw).FolderSlot(1, 5);
                Check.Equal(41, slot.ChipId, "chip id");
                Check.Equal('D', slot.Code, "code");
            });

            Check.Section("BN4 version (Red Sun / Blue Moon)");
            Check.Run("the version is told from the Navi chips only the other game cannot have", () =>
            {
                var s = Bn4Save.Open(Bn4Fixture.Build());
                Check.Equal(Bn4Version.Unknown, s.Version, "an empty save does not say");
                s.SetInLibrary(Bn4Data.FirstBlueMoonNaviChip, true);
                Check.Equal(Bn4Version.BlueMoon, s.GuessVersion(), "ProtoMan chip");
                s.SetInLibrary(Bn4Data.FirstBlueMoonNaviChip, false);
                s.SetInLibrary(Bn4Data.FirstRedSunNaviChip, true);
                Check.Equal(Bn4Version.RedSun, s.GuessVersion(), "Roll chip");
                s.SetInLibrary(Bn4Data.DuoChip, true);
                Check.Equal(Bn4Version.Unknown, s.GuessVersion(), "both: the save is not trustworthy");
            });
            Check.Run("Red Sun's one differing chip name", () =>
            {
                Check.Equal("Z-Saber", Bn4Data.ChipName(218), "default");
                Check.Equal("Z-Saber", Bn4Data.ChipName(218, Bn4Version.BlueMoon), "Blue Moon");
                Check.Equal("Z Saver", Bn4Data.ChipName(218, Bn4Version.RedSun), "Red Sun");
            });

            Check.Section("BN4 data tables");
            Check.Run("chip table shape", () =>
            {
                Check.Equal(Bn4Data.ChipCount, Bn4Data.ChipNames.Length, "names");
                Check.Equal(Bn4Data.ChipCount, Bn4Data.ChipCodes.Length, "codes");
                Check.Equal("Cannon", Bn4Data.ChipNames[1], "chip 1");
                Check.Equal("ABC*", Bn4Data.CodesOf(1), "Cannon's codes");
                Check.Equal(0, Bn4Data.CodesOf(0).Length, "chip 0 has none");
                Check.Equal(0, Bn4Data.CodesOf(999).Length, "unknown chip has none");
                Check.Equal(26, Bn4Data.CodeValue('*'), "* is 26");
                Check.Equal('C', Bn4Data.CodeLetter(2), "2 is C");
                for (int id = 1; id < Bn4Data.ChipCount; id++)
                    Check.True(Bn4Data.CodesOf(id).Length <= 4, "chip " + id + " has at most 4 codes");
            });
            Check.Run("SP chips map to the clear-time records", () =>
            {
                Check.Equal(20, Bn4Data.SpChipRecord.Count, "twenty SP chips");
                foreach (var pair in Bn4Data.SpChipRecord)
                    Check.True(pair.Value >= 0 && pair.Value < 20, "record in range for " + Bn4Data.ChipNames[pair.Key]);
                Check.Equal("ProtoMSP", Bn4Data.ChipNames[240], "ProtoMan SP");
                Check.Equal(6, Bn4Data.SpChipRecord[240], "ProtoMan SP uses record 6");
                Check.Equal(22, Bn4Data.ClearTimeNames.Length, "22 record names");
                Check.Equal(22, Bn4Data.SpAttackByStep.Length, "22 attack rows");
                foreach (int[] row in Bn4Data.SpAttackByStep)
                {
                    Check.Equal(11, row.Length, "11 steps per Navi");
                    for (int i = 1; i < row.Length; i++) Check.True(row[i] <= row[i - 1], "attack never rises as the time gets slower");
                }
            });
            Check.Run("SP attack steps follow the game's own time conversion", () =>
            {
                Check.Equal("10.00 s", Bn4Data.FormatTime(600), "600 frames");
                Check.Equal("12.64 s", Bn4Data.FormatTime(759), "759 frames (the game rounds the leftover 39 frames down to 64 hundredths)");
                Check.Equal(0, Bn4Data.SpStep(600), "10.00 s is the top step");
                Check.Equal(1, Bn4Data.SpStep(601), "one frame later is the next step");
                Check.Equal(2, Bn4Data.SpStep(759), "12.64 s");
                Check.Equal(10, Bn4Data.SpStep(28 * 60 + 1), "just over 28 s");
                Check.Equal(10, Bn4Data.SpStep(0xFFFE), "very slow");
                // NumberMan (record 7): 90 at the top, 80 between 12 and 14 s (as the tracker showed for a real save), 40 slowest
                Check.Equal(90, Bn4Data.SpAttack(7, 600), "Number, 10.00 s");
                Check.Equal(80, Bn4Data.SpAttack(7, 759), "Number, 12.64 s");
                Check.Equal(40, Bn4Data.SpAttack(7, 2000), "Number, 33 s");
            });
        }

        // ---- helpers ----

        /// <summary>Adds the checksum bytes that actually changed between two files (a small change may not carry into all four).</summary>
        static void AddChecksum(List<int> expect, byte[] before, byte[] after)
        {
            int at = 0x2208 + 0xF8 - 0x20;
            for (int i = 0; i < 4; i++) if (before[at + i] != after[at + i]) expect.Add(at + i);
        }

        static bool SequenceEqual(this byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }
    }
}
