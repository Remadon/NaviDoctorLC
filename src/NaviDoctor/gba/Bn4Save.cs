using System;
using System.Collections.Generic;
using System.IO;

namespace NaviDoctor.gba
{
    /// <summary>One chip code in the pack.</summary>
    public struct Bn4PackItem
    {
        public int ChipId;
        public int Slot;
        public char Code;
        public int Count;
    }

    /// <summary>One entry of a folder: a chip id and its code.</summary>
    public struct Bn4FolderSlot
    {
        public int ChipId;
        public char Code;
    }

    /// <summary>
    /// A Mega Man Battle Network 4 save from the Game Boy Advance games (Red Sun and Blue Moon): the 32 KiB SRAM image, or the
    /// 128 KiB file some emulators write, which is the same 32 KiB followed by 0xFF padding that is kept as it is.
    /// Layout notes and how each part was checked: save editing documentation/mmbn4_gba_save_editing.txt.
    ///
    /// The class keeps a decrypted working copy. Every edit changes the bytes the game itself changes when it does the same thing,
    /// including its anti-tamper check bytes, so ToBytes() gives back a file the game accepts.
    /// </summary>
    public sealed class Bn4Save
    {
        /// <summary>The size of the game's SRAM. The save data is the first 32 KiB of the file.</summary>
        public const int SaveSize = 0x8000;
        /// <summary>The size of the file mGBA/RetroArch writes for these games: 32 KiB of save, then 96 KiB of 0xFF.</summary>
        public const int PaddedSize = 0x20000;
        public const string VersionString = "ROCKMANEXE4 20031022";
        public const int MaxPackCount = 99;
        public const int ClearRecords = 22;
        public const int FolderCount = 3;
        public const int FolderSize = 30;
        public const int SubChipTypes = 6;
        public const uint MaxZenny = 9999999;
        public const uint MaxBugFrags = 9999;
        public const ushort NoClearTime = 0xFFFF;

        // ---- fixed (unshifted) positions ----
        const int KeyAt = 0x1554;           // the one byte every other byte is XORed with
        const int ShiftAt = 0x1550;         // u16: how far the main block has moved
        const int PlainTail = 0x73D2;       // bytes from here on are stored as they are
        const int TitleBase = 0x2208;       // + shift: where the version string is
        const int ChecksumBack = 0x20;      // the checksum sits this far before the version string
        const int CounterAt = 0x73D0;       // the pack's "newest" counter (u16, counts down)
        const int RecordsAt = 0x1610;       // 22 x u16 clear times, in frames
        const int RecordsCopyAt = 0x7230;   // second copy
        const int ItemSource = 0x240;       // source tables for the check bytes
        const int LibrarySource = 0x670;
        const int ZennyMaskAt = 0x180;      // the second copy of zenny is zenny XOR this word
        const int BugFragMaskAt = 0x1E94;

        // ---- positions that move with the shift (relative to the version string) ----
        const int ZennyBack = 0x64;         // zenny is 0x64 before the string, BugFrags 0x60 before it
        const int BugFragBack = 0x60;
        const int LibraryBits = 0x318;      // 40 bytes, one bit per chip id, id 0 = top bit of the first byte
        const int FolderBase = 0x424;       // 3 x 30 x u16: id = v & 0x1FF, code = v >> 9
        const int PackBase = 0x4DC;         // 12 bytes per chip id
        const int SubChipBase = 0x1490;     // 6 bytes

        // ---- positions that move with the shift (relative to the file start, add the shift) ----
        const int ItemChecks = 0x5768;      // 0x190 bytes
        const int LibraryChecks = 0x58FC;   // 0x200 bytes
        const int ZennyCopyAt = 0x5D04;
        const int BugFragCopyAt = 0x5D0C;
        const int EndOfShifted = 0x5E1C;    // everything above is below this + shift

        const int SubChipCheckIndex = 176;  // index of the first SubChip in the item check array

        readonly byte[] _raw;
        readonly byte[] _d;
        readonly byte _key;
        readonly int _shift;

        /// <summary>The game this save belongs to. The save itself does not say; see GuessVersion().</summary>
        public Bn4Version Version { get; set; }

        Bn4Save(byte[] raw, byte[] decrypted, byte key, int shift)
        {
            _raw = raw;
            _d = decrypted;
            _key = key;
            _shift = shift;
            Version = GuessVersion();
        }

        // ------------------------------------------------------------------------------------------ opening

        public static bool IsAcceptedSize(int length)
        {
            return length == SaveSize || length == PaddedSize;
        }

        /// <summary>True when the bytes are a BN4 GBA save. Never throws.</summary>
        public static bool TryOpen(byte[] raw, out Bn4Save save, out string problem)
        {
            save = null;
            problem = null;
            if (raw == null || !IsAcceptedSize(raw.Length))
            {
                problem = "A BN4 save file is " + SaveSize + " bytes (SRAM) or " + PaddedSize + " bytes (SRAM padded by an emulator).";
                return false;
            }
            byte key = raw[KeyAt];
            byte[] d = Decrypt(raw, key);
            int shift = d[ShiftAt] | (d[ShiftAt + 1] << 8);
            if (shift > 0x1000 || EndOfShifted + shift > SaveSize || TitleBase + shift + 0x14A0 + 0xBC > PlainTail)
            {
                problem = "The block shift " + shift + " is out of range, so this is not a BN4 save (or it is damaged).";
                return false;
            }
            for (int i = 0; i < VersionString.Length; i++)
            {
                if (d[TitleBase + shift + i] != VersionString[i])
                {
                    problem = "The version string \"" + VersionString + "\" is not where a BN4 save keeps it.";
                    return false;
                }
            }
            save = new Bn4Save((byte[])raw.Clone(), d, key, shift);
            return true;
        }

        public static Bn4Save Open(byte[] raw)
        {
            Bn4Save save;
            string problem;
            if (!TryOpen(raw, out save, out problem)) throw new InvalidDataException(problem);
            return save;
        }

        public static Bn4Save Load(string path)
        {
            return Open(File.ReadAllBytes(path));
        }

        static byte[] Decrypt(byte[] raw, byte key)
        {
            byte[] d = (byte[])raw.Clone();
            for (int i = 0; i < PlainTail; i++)
            {
                if (i >= KeyAt && i < KeyAt + 4) continue;
                d[i] = (byte)(raw[i] ^ key);
            }
            return d;
        }

        // ------------------------------------------------------------------------------------------ envelope

        public int Shift { get { return _shift; } }
        int T { get { return TitleBase + _shift; } }

        public uint StoredChecksum { get { return U32(T - ChecksumBack); } }

        /// <summary>The sum of every decrypted byte below 0x73D2, minus the checksum's own four bytes, plus 0x22.</summary>
        public uint CalculateChecksum()
        {
            uint sum = 0x22;
            for (int i = 0; i < PlainTail; i++) sum += _d[i];
            for (int i = 0; i < 4; i++) sum -= _d[T - ChecksumBack + i];
            return sum;
        }

        public bool ChecksumValid { get { return StoredChecksum == CalculateChecksum(); } }

        /// <summary>Gives the file back: checksum rewritten, bytes encrypted again, the unencrypted tail untouched.</summary>
        public byte[] ToBytes()
        {
            byte[] d = (byte[])_d.Clone();
            uint sum = 0x22;
            for (int i = 0; i < PlainTail; i++) sum += d[i];
            for (int i = 0; i < 4; i++) sum -= d[T - ChecksumBack + i];
            PutU32(d, T - ChecksumBack, sum);

            byte[] raw = (byte[])_raw.Clone();
            for (int i = 0; i < PlainTail; i++)
            {
                if (i >= KeyAt && i < KeyAt + 4) continue;
                raw[i] = (byte)(d[i] ^ _key);
            }
            return raw;
        }

        public void Save(string path)
        {
            File.WriteAllBytes(path, ToBytes());
        }

        // ------------------------------------------------------------------------------------------ small helpers

        uint U32(int at) { return (uint)(_d[at] | (_d[at + 1] << 8) | (_d[at + 2] << 16) | (_d[at + 3] << 24)); }
        ushort U16(int at) { return (ushort)(_d[at] | (_d[at + 1] << 8)); }
        void PutU32(int at, uint v) { PutU32(_d, at, v); }
        static void PutU32(byte[] b, int at, uint v)
        {
            b[at] = (byte)v; b[at + 1] = (byte)(v >> 8); b[at + 2] = (byte)(v >> 16); b[at + 3] = (byte)(v >> 24);
        }
        void PutU16(int at, int v) { _d[at] = (byte)v; _d[at + 1] = (byte)(v >> 8); }

        static void CheckChip(int chipId)
        {
            if (chipId < 1 || chipId >= Bn4Data.ChipCount) throw new ArgumentOutOfRangeException("chipId", "There is no chip " + chipId + ".");
        }

        // ------------------------------------------------------------------------------------------ zenny and BugFrags

        /// <summary>Zenny. The game keeps a second copy (XORed with a word from elsewhere in the save), which is kept in step.</summary>
        public uint Zenny
        {
            get { return U32(T - ZennyBack); }
            set
            {
                if (value > MaxZenny) throw new ArgumentOutOfRangeException("value", "The most zenny you can hold is " + MaxZenny + ".");
                PutU32(T - ZennyBack, value);
                PutU32(ZennyCopyAt + _shift, value ^ U32(ZennyMaskAt));
            }
        }

        public uint BugFrags
        {
            get { return U32(T - BugFragBack); }
            set
            {
                if (value > MaxBugFrags) throw new ArgumentOutOfRangeException("value", "The most BugFrags you can hold is " + MaxBugFrags + ".");
                PutU32(T - BugFragBack, value);
                PutU32(BugFragCopyAt + _shift, value ^ U32(BugFragMaskAt));
            }
        }

        /// <summary>True when the second copies of zenny and BugFrags agree with the first.</summary>
        public bool CurrencyCopiesAgree
        {
            get
            {
                return U32(ZennyCopyAt + _shift) == (Zenny ^ U32(ZennyMaskAt))
                    && U32(BugFragCopyAt + _shift) == (BugFrags ^ U32(BugFragMaskAt));
            }
        }

        // ------------------------------------------------------------------------------------------ Library

        public bool InLibrary(int chipId)
        {
            CheckChip(chipId);
            return (_d[T + LibraryBits + chipId / 8] & (0x80 >> (chipId % 8))) != 0;
        }

        /// <summary>
        /// Adds a chip to (or takes it out of) the Library, the way the game does: the bit and the chip's check byte.
        /// Taking a chip out puts its check byte back to the "never obtained" value.
        /// </summary>
        public void SetInLibrary(int chipId, bool present)
        {
            CheckChip(chipId);
            int at = T + LibraryBits + chipId / 8;
            int bit = 0x80 >> (chipId % 8);
            byte source = _d[LibrarySource + chipId];
            if (present)
            {
                _d[at] |= (byte)bit;
                _d[LibraryChecks + _shift + chipId] = (byte)(source ^ 0x47);
            }
            else
            {
                _d[at] &= (byte)~bit;
                _d[LibraryChecks + _shift + chipId] = (byte)(255 - source);
            }
        }

        // ------------------------------------------------------------------------------------------ pack

        int PackAt(int chipId) { return T + PackBase + 12 * chipId; }

        /// <summary>How many of a chip's code slot (0-3, the position in Bn4Data.CodesOf) you hold.</summary>
        public int PackCount(int chipId, int slot)
        {
            CheckChip(chipId);
            CheckSlot(chipId, slot);
            return _d[PackAt(chipId) + slot];
        }

        static void CheckSlot(int chipId, int slot)
        {
            if (slot < 0 || slot >= Bn4Data.CodesOf(chipId).Length) throw new ArgumentOutOfRangeException("slot", "Chip " + chipId + " has no code slot " + slot + ".");
        }

        /// <summary>
        /// Sets how many of one chip code are in the pack. Going up stamps the entry with the pack's "newest" counter and
        /// registers the chip in the Library, exactly as picking one up in the game does. Going down to 0 clears the entry.
        /// </summary>
        public void SetPackCount(int chipId, int slot, int count)
        {
            CheckChip(chipId);
            CheckSlot(chipId, slot);
            if (count < 0 || count > MaxPackCount) throw new ArgumentOutOfRangeException("count", "A pack holds 0 to " + MaxPackCount + " of a chip.");
            int entry = PackAt(chipId);
            int before = _d[entry + slot];
            if (count == before) return;
            if (count == 0)
            {
                _d[entry + slot] = 0;
                PutU16(entry + 4 + 2 * slot, 0);
                return;
            }
            if (count > before)
            {
                // picking a chip up stamps it as the newest one (the counter counts down) and registers it in the Library
                int order = U16(CounterAt);
                PutU16(entry + 4 + 2 * slot, order);
                if (order > 0) PutU16(CounterAt, order - 1);
                SetInLibrary(chipId, true);
            }
            _d[entry + slot] = (byte)count;
        }

        /// <summary>Finds the slot of a code letter (A-Z or *) for a chip; false when the chip does not come in that code.</summary>
        public static bool TryFindSlot(int chipId, char code, out int slot)
        {
            slot = Bn4Data.CodesOf(chipId).IndexOf(char.ToUpperInvariant(code));
            return slot >= 0;
        }

        /// <summary>Every chip code with at least one copy in the pack, in chip id order.</summary>
        public List<Bn4PackItem> PackItems()
        {
            var list = new List<Bn4PackItem>();
            for (int id = 1; id < Bn4Data.ChipCount; id++)
            {
                string codes = Bn4Data.CodesOf(id);
                for (int slot = 0; slot < codes.Length; slot++)
                {
                    int count = _d[PackAt(id) + slot];
                    if (count > 0) list.Add(new Bn4PackItem { ChipId = id, Slot = slot, Code = codes[slot], Count = count });
                }
            }
            return list;
        }

        // ------------------------------------------------------------------------------------------ SubChips

        /// <summary>MiniEnrg, FullEnrg, SneakRun, Untrap, LocEnemy, Unlocker (index 0-5).</summary>
        public int SubChip(int index)
        {
            if (index < 0 || index >= SubChipTypes) throw new ArgumentOutOfRangeException("index");
            return _d[T + SubChipBase + index];
        }

        public void SetSubChip(int index, int count)
        {
            if (index < 0 || index >= SubChipTypes) throw new ArgumentOutOfRangeException("index");
            if (count < 0 || count > 99) throw new ArgumentOutOfRangeException("count", "Keep SubChips between 0 and 99.");
            _d[T + SubChipBase + index] = (byte)count;
            int check = ItemChecks + _shift + SubChipCheckIndex + index;
            byte source = _d[ItemSource + SubChipCheckIndex + index];
            // a SubChip you hold must carry the "obtained" check byte; when none are left the game's own saves keep it
            if (count > 0) _d[check] = (byte)(source ^ 0x71);
        }

        // ------------------------------------------------------------------------------------------ folders (read only)

        /// <summary>One slot of folder 0-2 (slot 0-29). The id is 0 for an empty slot.</summary>
        public Bn4FolderSlot FolderSlot(int folder, int slot)
        {
            if (folder < 0 || folder >= FolderCount || slot < 0 || slot >= FolderSize) throw new ArgumentOutOfRangeException();
            int v = U16(T + FolderBase + 2 * (folder * FolderSize + slot));
            return new Bn4FolderSlot { ChipId = v & 0x1FF, Code = Bn4Data.CodeLetter(v >> 9) };
        }

        // ------------------------------------------------------------------------------------------ clear times

        /// <summary>Best Busting Level S time against one Navi's omega form, in frames (60 per second). 0xFFFF = none.</summary>
        public int ClearFrames(int record)
        {
            if (record < 0 || record >= ClearRecords) throw new ArgumentOutOfRangeException("record");
            return U16(RecordsAt + 2 * record);
        }

        /// <summary>Writes a time to both copies the game keeps. Pass NoClearTime to forget it.</summary>
        public void SetClearFrames(int record, int frames)
        {
            if (record < 0 || record >= ClearRecords) throw new ArgumentOutOfRangeException("record");
            if (frames < 1 || frames > 0xFFFF) throw new ArgumentOutOfRangeException("frames");
            PutU16(RecordsAt + 2 * record, frames);
            PutU16(RecordsCopyAt + 2 * record, frames);
        }

        public bool ClearTimeCopiesAgree
        {
            get
            {
                for (int i = 0; i < ClearRecords; i++)
                {
                    if (U16(RecordsAt + 2 * i) != U16(RecordsCopyAt + 2 * i)) return false;
                }
                return true;
            }
        }

        // ------------------------------------------------------------------------------------------ version

        /// <summary>
        /// The save does not name its game. The Navi chips do: Blue Moon can only hold ids 239-256 and Duo, Red Sun only 221-238.
        /// Returns Unknown when the Library has neither.
        /// </summary>
        public Bn4Version GuessVersion()
        {
            bool red = false, blue = false;
            for (int id = 1; id < Bn4Data.ChipCount; id++)
            {
                if (!InLibrary(id)) continue;
                Bn4Version only = Bn4Data.ExclusiveTo(id);
                if (only == Bn4Version.RedSun) red = true;
                else if (only == Bn4Version.BlueMoon) blue = true;
            }
            if (red && !blue) return Bn4Version.RedSun;
            if (blue && !red) return Bn4Version.BlueMoon;
            return Bn4Version.Unknown;
        }

        // ------------------------------------------------------------------------------------------ self check

        /// <summary>
        /// Chips whose Library bit is set but whose check byte is not the "obtained" value, plus SubChips held without it.
        /// A save the game wrote never has any (saves with some were rejected by the game). The reverse, a check byte that says
        /// "obtained" for something now gone, is normal and is not reported.
        /// </summary>
        public List<string> FindUnverifiedEntries()
        {
            var problems = new List<string>();
            for (int id = 1; id < Bn4Data.ChipCount; id++)
            {
                if (InLibrary(id) && _d[LibraryChecks + _shift + id] != (byte)(_d[LibrarySource + id] ^ 0x47))
                    problems.Add("Library: " + Bn4Data.ChipName(id, Version) + " is registered but its check byte is wrong");
            }
            for (int i = 0; i < SubChipTypes; i++)
            {
                if (SubChip(i) > 0 && _d[ItemChecks + _shift + SubChipCheckIndex + i] != (byte)(_d[ItemSource + SubChipCheckIndex + i] ^ 0x71))
                    problems.Add("SubChip " + i + " is held but its check byte is wrong");
            }
            return problems;
        }
    }
}
