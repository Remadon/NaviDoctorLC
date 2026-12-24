using System;

namespace NaviDoctor.gba
{
    /// <summary>The two Mega Man Battle Network 4 games. They share one save layout.</summary>
    public enum Bn4Version
    {
        /// <summary>Not known (yet). Everything that does not depend on the version still works.</summary>
        Unknown,
        RedSun,
        BlueMoon
    }

    /// <summary>Hand written helpers and constants for the generated BN4 tables (Bn4Data.Generated.cs).</summary>
    public static partial class Bn4Data
    {
        /// <summary>Chip ids 0..312 exist; the pack and the Library have room for 320.</summary>
        public const int ChipCount = 313;

        // The ROM's chip table has a flag in byte 22 of each 44 byte entry that marks the Navi chips of the OTHER game.
        // (In Blue Moon it is 1 for ids 221-238 and 0 for 239-256; in Red Sun it is the other way round.)
        public const int FirstRedSunNaviChip = 221, LastRedSunNaviChip = 238;
        public const int FirstBlueMoonNaviChip = 239, LastBlueMoonNaviChip = 256;
        public const int DuoChip = 311; // Blue Moon only: Red Sun's chip table has no data for it

        /// <summary>Which game a chip can only be found in, or Unknown when it exists in both.</summary>
        public static Bn4Version ExclusiveTo(int chipId)
        {
            if (chipId >= FirstRedSunNaviChip && chipId <= LastRedSunNaviChip) return Bn4Version.RedSun;
            if (chipId >= FirstBlueMoonNaviChip && chipId <= LastBlueMoonNaviChip) return Bn4Version.BlueMoon;
            if (chipId == DuoChip) return Bn4Version.BlueMoon;
            return Bn4Version.Unknown;
        }

        /// <summary>The chip's name. Red Sun's text differs from Blue Moon's in exactly one entry that matters here.</summary>
        public static string ChipName(int chipId, Bn4Version version = Bn4Version.Unknown)
        {
            if (chipId < 0 || chipId >= ChipCount) return "#" + chipId;
            if (version == Bn4Version.RedSun && chipId == 218) return "Z Saver";
            return ChipNames[chipId];
        }

        /// <summary>The code letters of a chip in pack-slot order, e.g. "ABC*". Empty when the chip does not exist.</summary>
        public static string CodesOf(int chipId)
        {
            return (chipId >= 0 && chipId < ChipCount) ? ChipCodes[chipId] : string.Empty;
        }

        /// <summary>The number the game stores for a code letter: A-Z = 0-25, * = 26.</summary>
        public static int CodeValue(char letter)
        {
            if (letter == '*') return 26;
            if (letter >= 'A' && letter <= 'Z') return letter - 'A';
            throw new ArgumentOutOfRangeException("letter");
        }

        public static char CodeLetter(int value)
        {
            if (value == 26) return '*';
            if (value >= 0 && value < 26) return (char)('A' + value);
            return '?';
        }

        // ---- SP Navi chips: attack power comes from the best S-rank time against that Navi's omega form ----

        /// <summary>A time of 10.00 s or faster is the top step: 600 frames.</summary>
        public const int FullPowerFrames = 600;

        /// <summary>The ten time limits (hundredths of a second) the game compares against: 10.00, 12.00 ... 28.00.</summary>
        public static readonly int[] SpStepLimits = { 1000, 1200, 1400, 1600, 1800, 2000, 2200, 2400, 2600, 2800 };

        /// <summary>The game's own frame to hundredths conversion: whole seconds, then the leftover frames times 1.6667.</summary>
        public static int FramesToHundredths(int frames)
        {
            return frames / 60 * 100 + ((frames % 60) * 109226 >> 16);
        }

        /// <summary>0 = top step (10.00 s or faster) ... 10 = slower than 28.00 s.</summary>
        public static int SpStep(int frames)
        {
            int t = FramesToHundredths(frames);
            for (int i = 0; i < SpStepLimits.Length; i++)
            {
                if (t <= SpStepLimits[i]) return i;
            }
            return SpStepLimits.Length;
        }

        /// <summary>Attack power (per hit for chips that hit more than once) an SP chip gets from a clear-time record.</summary>
        public static int SpAttack(int record, int frames)
        {
            return SpAttackByStep[record][SpStep(frames)];
        }

        public static string FormatTime(int frames)
        {
            int h = FramesToHundredths(frames);
            return (h / 100) + "." + (h % 100).ToString("00") + " s";
        }
    }
}
