using System;
using System.Collections.Generic;
using NaviDoctor.models;

namespace NaviDoctor.gba
{
    /// <summary>How far support for a Game Boy Advance game has got.</summary>
    public enum GbaSupport
    {
        /// <summary>Nothing yet. The game's goalposts are in docs/gba/ROADMAP.md and in the NaviDoctor.Tests project.</summary>
        Planned,
        /// <summary>The save is recognised and the user is told so, but nothing can be edited.</summary>
        Recognized,
        /// <summary>The save can be opened, edited and written back.</summary>
        Editable
    }

    /// <summary>
    /// One Battle Network game on the GBA, with all of its versions. Games that came in two versions
    /// (BN3, BN4, BN5, BN6) list both, and every one of them has to be handled.
    /// </summary>
    public sealed class GbaFamily
    {
        public string Name { get; private set; }
        public GameTitle.Title[] Versions { get; private set; }
        public GbaSupport Support { get; private set; }

        /// <summary>One line saying what is known and what is missing.</summary>
        public string Status { get; private set; }

        public bool HasTwoVersions { get { return Versions.Length > 1; } }

        internal GbaFamily(string name, GbaSupport support, string status, params GameTitle.Title[] versions)
        {
            Name = name;
            Support = support;
            Status = status;
            Versions = versions;
        }

        public override string ToString() { return Name; }
    }

    /// <summary>The Game Boy Advance Battle Network games and how far each one has got.</summary>
    public static class GbaFamilies
    {
        public static readonly GbaFamily BN1 = new GbaFamily("Mega Man Battle Network", GbaSupport.Recognized,
            "Recognised by the version string in the clear at 0x3FC of the 32 KiB save. Checksum, stats, chips and Library are not mapped yet.",
            GameTitle.Title.MegaManBattleNetwork);

        public static readonly GbaFamily BN2 = new GbaFamily("Mega Man Battle Network 2", GbaSupport.Planned,
            "Not started. The ROM carries the version string \"ROCKMANEXE2 20011016\"; where the save keeps it is unchecked.",
            GameTitle.Title.MegaManBattleNetwork2);

        public static readonly GbaFamily BN3 = new GbaFamily("Mega Man Battle Network 3", GbaSupport.Planned,
            "Not started. White and Blue both have to be handled. The Blue ROM carries \"ROCKMANEXE3 20021002\"; White and the save layout are unchecked.",
            GameTitle.Title.MegaManBattleNetwork3White, GameTitle.Title.MegaManBattleNetwork3Blue);

        public static readonly GbaFamily BN4 = new GbaFamily("Mega Man Battle Network 4", GbaSupport.Editable,
            "Blue Moon is checked against real saves. Red Sun uses the same layout according to the ROMs, but no Red Sun save has been tried.",
            GameTitle.Title.MegaManBattleNetwork4RedSun, GameTitle.Title.MegaManBattleNetwork4BlueMoon);

        public static readonly GbaFamily BN5 = new GbaFamily("Mega Man Battle Network 5", GbaSupport.Planned,
            "Not started. Team Protoman and Team Colonel both have to be handled. The ROMs carry no version string like BN1-BN4 do.",
            GameTitle.Title.MegaManBattleNetwork5TeamProtoman, GameTitle.Title.MegaManBattleNetwork5TeamColonel);

        public static readonly GbaFamily BN6 = new GbaFamily("Mega Man Battle Network 6", GbaSupport.Planned,
            "Not started. Cybeast Gregar and Cybeast Falzar both have to be handled. The ROMs carry no version string like BN1-BN4 do.",
            GameTitle.Title.MegaManBattleNetwork6CybeastGregar, GameTitle.Title.MegaManBattleNetwork6CybeastFalzar);

        public static readonly IList<GbaFamily> All = new[] { BN1, BN2, BN3, BN4, BN5, BN6 };
    }

    /// <summary>What GbaSaves.Detect found out about a file.</summary>
    public sealed class GbaDetection
    {
        /// <summary>The right size for a GBA save (32 KiB, or 128 KiB as some emulators write it). Legacy Collection saves are never this size.</summary>
        public bool IsGbaSized { get; internal set; }

        /// <summary>The game, when it could be told. Null for a GBA-sized file that is not recognised.</summary>
        public GbaFamily Family { get; internal set; }

        /// <summary>The opened save when Family is BN4.</summary>
        public Bn4Save Bn4 { get; internal set; }

        /// <summary>Something to show the user.</summary>
        public string Message { get; internal set; }

        public bool CanEdit { get { return Family != null && Family.Support == GbaSupport.Editable; } }
    }

    public static class GbaSaves
    {
        public const int SaveSize = Bn4Save.SaveSize;

        const string Bn1VersionString = "ROCKMAN EXE 20010727";
        const int Bn1VersionAt = 0x3FC;

        /// <summary>True for the file sizes GBA saves come in. Cheap, so a caller can test it before reading a file.</summary>
        public static bool IsGbaSize(long length)
        {
            return length == Bn4Save.SaveSize || length == Bn4Save.PaddedSize;
        }

        /// <summary>Works out which GBA game a file belongs to. Never throws.</summary>
        public static GbaDetection Detect(byte[] data)
        {
            var result = new GbaDetection();
            if (data == null || !IsGbaSize(data.Length))
            {
                result.Message = "Not a GBA save (those are 32768 bytes, or 131072 when an emulator pads them).";
                return result;
            }
            result.IsGbaSized = true;

            Bn4Save bn4;
            string problem;
            if (Bn4Save.TryOpen(data, out bn4, out problem))
            {
                result.Family = GbaFamilies.BN4;
                result.Bn4 = bn4;
                result.Message = "Mega Man Battle Network 4 (GBA)";
                return result;
            }

            if (HasText(data, Bn1VersionAt, Bn1VersionString))
            {
                result.Family = GbaFamilies.BN1;
                result.Message = GbaFamilies.BN1.Name + " (GBA) was recognised, but editing it is not supported yet.";
                return result;
            }

            result.Message = "This is the right size for a GBA save, but it is not one NaviDoctor recognises yet. "
                + "Only Battle Network 4 can be edited so far (BN1 is recognised); BN2, BN3, BN5 and BN6 are planned.";
            return result;
        }

        static bool HasText(byte[] data, int at, string text)
        {
            if (at + text.Length > data.Length) return false;
            for (int i = 0; i < text.Length; i++)
            {
                if (data[at + i] != text[i]) return false;
            }
            return true;
        }
    }
}
