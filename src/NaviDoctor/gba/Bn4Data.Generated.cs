// Generated file: do not edit by hand.
// Data tables for Mega Man Battle Network 4 (GBA). Names, code lists and the SP attack table were read from the US Blue Moon ROM;
// where Red Sun differs it is handled in Bn4Data.cs (ExclusiveTo, ChipName). See save editing documentation/mmbn4_gba_save_editing.txt.
//
using System.Collections.Generic;

namespace NaviDoctor.gba
{
    public static partial class Bn4Data
    {
        /// <summary>Chip names by chip id (0 is unused). Ids above the last entry do not exist.</summary>
        public static readonly string[] ChipNames =
        {
            "", "Cannon", "HiCannon", "M-Cannon", "AirShot", "Blizzard",
            "HeatBrth", "Silence", "Tornado", "WideSht1", "WideSht2", "WideSht3",
            "FlmLine1", "FlmLine2", "FlmLine3", "Vulcan1", "Vulcan2", "Vulcan3",
            "Spreader", "HeatShot", "Heat-V", "HeatSide", "Bubbler", "Bub-V",
            "BublSide", "ElemFlar", "ElemIce", "Static", "LifeSync", "MiniBomb",
            "EnergBom", "MegEnBom", "GunDelS1", "GunDelS2", "GunDelS3", "MagBolt1",
            "MagBolt2", "MagBolt3", "Binder1", "Binder2", "Binder3", "BugBomb",
            "ElecShok", "WoodPwdr", "Ball", "Geyser", "BlkBomb", "SandRing",
            "Sword", "WideSwrd", "LongSwrd", "WideBlde", "LongBlde", "WindRack",
            "CustSwrd", "VarSwrd", "Slasher", "Thunder1", "Thunder2", "Thunder3",
            "Counter1", "Counter2", "Counter3", "AirHoc1", "AirHoc2", "AirHoc3",
            "CircGun1", "CircGun2", "CircGun3", "TwnFng1", "TwnFng2", "TwnFng3",
            "WhitWeb1", "WhitWeb2", "WhitWeb3", "Boomer1", "Boomer2", "Boomer3",
            "SidBmbo1", "SidBmbo2", "SidBmbo3", "Lance", "Hole", "Wind",
            "Fan", "BoyBomb1", "BoyBomb2", "BoyBomb3", "Guard1", "Guard2",
            "Guard3", "CrakOut", "DublCrak", "TripCrak", "Magnum", "MetaGel",
            "Snake", "TimeBomb", "Mine", "RockCube", "Fanfare", "Discord",
            "Timpani", "VDoll", "BigHamr1", "BigHamr2", "BigHamr3", "Recov10",
            "Recov30", "Recov50", "Recov80", "Recov120", "Recov150", "Recov200",
            "Recov300", "Repair", "PanlGrab", "AreaGrab", "GrabRvng", "GrabBnsh",
            "SloGauge", "FstGauge", "PnlRetrn", "Geddon1", "Geddon2", "Geddon3",
            "ElemLeaf", "ColorPt", "ElemSand", "Blinder", "MokoRus1", "MokoRus2",
            "MokoRus3", "Invis", "PopUp", "Barrier", "Barr100", "Barr200",
            "NrthWind", "HolyPanl", "AntiFire", "AntiWatr", "AntiElec", "AntiWood",
            "AntiNavi", "AntiDmg", "AntiSwrd", "AntiRecv", "CopyDmg", "Atk+10",
            "Navi+20", "RollAro1", "RollAro2", "RollAro3", "GutPnch1", "GutPnch2",
            "GutPnch3", "PropBom1", "PropBom2", "PropBom3", "SeekBom1", "SeekBom2",
            "SeekBom3", "Meteors1", "Meteors2", "Meteors3", "Ligtnin1", "Ligtnin2",
            "Ligtnin3", "HawkCut1", "HawkCut2", "HawkCut3", "NumbrBl1", "NumbrBl2",
            "NumbrBl3", "MetlGer1", "MetlGer2", "MetlGer3", "PanlSht1", "PanlSht2",
            "PanlSht3", "AquaUp1", "AquaUp2", "AquaUp3", "GreenWd1", "GreenWd2",
            "GreenWd3", "DrkCanon", "DrkSword", "DarkBomb", "DrkVulcn", "DrkLance",
            "DrkSpred", "DrkStage", "DrkRecov", "", "", "",
            "", "", "", "LifeAura", "Muramasa", "Guardian",
            "Anubis", "Atk+30", "BugFix", "DblPoint", "Snctuary", "FullCust",
            "ShotStar", "BugChain", "Jealousy", "ElemDark", "BlakWing", "GodHammr",
            "DrkLine", "NeoVari", "Z-Saber", "GunDSlEX", "SuprVulc", "Roll",
            "RollSP", "RollDS", "GutsMan", "GutsMnSP", "GutsMnDS", "WindMan",
            "WindMnSP", "WindMnDS", "SearchMn", "SrchMnSP", "SrchMnDS", "FireMan",
            "FireMnSP", "FireMnDS", "ThundrMn", "ThunMnSP", "ThunMnDS", "ProtoMan",
            "ProtoMSP", "ProtoMDS", "NumberMn", "NumbMnSP", "NumbMnDS", "MetalMan",
            "MetlMnSP", "MetlMnDS", "JunkMan", "JunkMnSP", "JunkMnDS", "AquaMan",
            "AquaMnSP", "AquaMnDS", "WoodMan", "WoodMnSP", "WoodMnDS", "TopMan",
            "TopMnSP", "TopMnDS", "ShadeMan", "ShadMnSP", "ShadMnDS", "BurnerMn",
            "BurnMnSP", "BurnMnDS", "ColdMan", "ColdMnSP", "ColdMnDS", "SparkMan",
            "SprkMnSP", "SprkMnDS", "LaserMan", "LasrMnSP", "LasrMnDS", "KendoMan",
            "KendMnSP", "KendMnDS", "VideoMan", "VideMnSP", "VideMnDS", "Marking",
            "CannMode", "BallMode", "SwrdMode", "FirePlus", "ThunPlus", "AquaPowr",
            "WoodPowr", "BlakWeap", "FinalGun", "", "", "",
            "", "", "", "", "", "",
            "", "Bass", "DeltaRay", "BugCurse", "RedSun", "SignlRed",
            "BassAnly", "HolyDrem", "BlakBarr", "BlueMoon", "BugCharg", "Duo",
            "PrixPowr",
        };

        /// <summary>The code letters a chip comes in, in the order the ROM lists them (slot 0..3 of its pack entry). * is the wildcard code.</summary>
        public static readonly string[] ChipCodes =
        {
            "", "ABC*", "CDE", "EFG", "ASV*", "HJV*", "DKO*", "CMR*", "ELT", "CDE*",
            "LMN", "STU", "FGH*", "DEF", "JKL", "ESV*", "BHO", "OTW", "LMN*", "BCD*",
            "CDE", "DEF", "PQR*", "CDE", "DEF", "KNP", "HQV", "BGZ*", "NQY", "BLT*",
            "ENT*", "DJW", "AGM*", "BGS", "CGT", "BCD*", "EFG", "ABC", "COS*", "ATY",
            "EIO", "BGZ*", "JLS*", "FTW*", "BTV*", "BLV", "DHZ", "CRS*", "ELS", "ELS",
            "ELS", "CKS", "GRS", "ALR*", "BPS", "CJV", "FHR", "BLP*", "HSP", "ITW",
            "FMT*", "BHL*", "ANV", "DEF*", "IJK", "UVW", "HTZ", "DGT", "JMR", "ABC*",
            "OPQ", "FGH", "DLR*", "CEY*", "KOV*", "LMN*", "LMN", "STU", "BIR*", "HOS",
            "AFU", "AGR*", "*", "*", "*", "EJM", "ISW", "GTV", "ALV*", "CGP*",
            "FRT*", "*", "BLR*", "BLR*", "HQV", "KTZ", "DMR", "JKL", "CHZ", "*",
            "EGN*", "DTV*", "PTZ*", "IOY", "BRO", "GJW", "DVZ", "ALN*", "FHR*", "ELS*",
            "BJO*", "FJQ*", "CTZ", "HMW", "JNY", "IPR*", "KOY*", "EMS*", "DJN", "EKP",
            "EHV*", "IQU*", "*", "JKW", "NTY", "HQU", "CDI", "*", "ALS*", "*",
            "CIM", "GKU", "OTY", "*", "JPY*", "ADZ*", "PQW", "IOU", "ENT*", "*",
            "K", "D", "H", "M", "JMT", "KMR", "CIN*", "BDG*", "*", "*",
            "*", "AFT", "DRW", "QYZ", "BEN", "GPY", "MQT", "EGP*", "FVZ", "HJQ",
            "BRS*", "CIO", "MUW", "GLS*", "MQT", "CRZ", "LTW*", "AEV", "HJQ", "HNO",
            "FSV", "INZ", "ELW", "AEP", "LTY", "AMP*", "CEG*", "ILQ*", "AHS*", "CGT*",
            "FJN*", "BSZ", "IPU", "FKW", "GJY", "DKP", "ENP", "ABC*", "ABC*", "ABC*",
            "ABC*", "ABC*", "ABC*", "ABC*", "ABC*", "", "", "", "", "",
            "", "D", "M", "O", "A", "*", "B*", "*", "S", "*",
            "R", "C*", "J", "E", "W", "G", "L*", "N", "Z", "G",
            "V", "R", "R", "R", "G", "G", "G", "W", "W", "W",
            "S", "S", "S", "F", "F", "F", "T", "T", "T", "B",
            "B", "B", "N", "N", "N", "M", "M", "M", "J", "J",
            "J", "A", "A", "A", "W", "W", "W", "T", "T", "T",
            "X", "X", "X", "B", "B", "B", "C", "C", "C", "S",
            "S", "S", "L", "L", "L", "K", "K", "K", "V", "V",
            "V", "ABC*", "ABC*", "ABC*", "ABC*", "ABC*", "ABC*", "ABC*", "ABC*", "ABC*",
            "ABC*", "", "", "", "", "", "", "", "", "",
            "", "X", "Z", "C", "R", "S", "X", "H", "A", "B",
            "C", "D", "G",
        };

        /// <summary>SP Navi chips: chip id -> index of the clear-time record that sets the chip's attack power.</summary>
        public static readonly Dictionary<int, int> SpChipRecord = new Dictionary<int, int>
        {
            { 222, 0 }, // RollSP
            { 225, 1 }, // GutsMnSP
            { 228, 2 }, // WindMnSP
            { 231, 3 }, // SrchMnSP
            { 234, 4 }, // FireMnSP
            { 237, 5 }, // ThunMnSP
            { 240, 6 }, // ProtoMSP
            { 243, 7 }, // NumbMnSP
            { 246, 8 }, // MetlMnSP
            { 249, 9 }, // JunkMnSP
            { 252, 10 }, // AquaMnSP
            { 255, 11 }, // WoodMnSP
            { 258, 12 }, // TopMnSP
            { 261, 13 }, // ShadMnSP
            { 264, 14 }, // BurnMnSP
            { 267, 15 }, // ColdMnSP
            { 270, 16 }, // SprkMnSP
            { 273, 17 }, // LasrMnSP
            { 276, 18 }, // KendMnSP
            { 279, 19 }, // VideMnSP
        };

        /// <summary>Names of the 22 clear-time records, in save order.</summary>
        public static readonly string[] ClearTimeNames =
        {
            "Roll", "GutsMan", "WindMan", "SearchMan", "FireMan", "ThunderMan",
            "ProtoMan", "NumberMan", "MetalMan", "JunkMan", "AquaMan", "WoodMan",
            "TopMan", "ShadeMan", "BurnMan", "ColdMan", "SparkMan", "LaserMan",
            "KendoMan", "VideoMan", "Bass", "Bass (second record)",
        };

        /// <summary>ROM table at 0x08018B48: attack power per record for each of the 11 time steps (10, 12, 14 ... 28 seconds, then slower).</summary>
        public static readonly int[][] SpAttackByStep =
        {
            new[] { 80, 75, 70, 65, 60, 55, 50, 45, 40, 35, 30 }, // Roll
            new[] { 200, 190, 180, 170, 160, 150, 140, 130, 120, 110, 100 }, // GutsMan
            new[] { 100, 95, 90, 85, 80, 75, 70, 65, 60, 55, 50 }, // WindMan
            new[] { 75, 70, 65, 60, 55, 50, 45, 40, 35, 30, 25 }, // SearchMan
            new[] { 250, 240, 230, 220, 210, 200, 190, 180, 170, 160, 150 }, // FireMan
            new[] { 220, 210, 200, 190, 180, 170, 160, 150, 140, 130, 120 }, // ThunderMan
            new[] { 240, 230, 220, 210, 200, 190, 180, 170, 160, 150, 140 }, // ProtoMan
            new[] { 90, 85, 80, 75, 70, 65, 60, 55, 50, 45, 40 }, // NumberMan
            new[] { 300, 290, 280, 270, 260, 250, 240, 230, 220, 210, 200 }, // MetalMan
            new[] { 200, 190, 180, 170, 160, 150, 140, 130, 120, 110, 100 }, // JunkMan
            new[] { 180, 170, 160, 150, 140, 130, 120, 110, 100, 90, 80 }, // AquaMan
            new[] { 250, 240, 230, 220, 210, 200, 190, 180, 170, 160, 150 }, // WoodMan
            new[] { 80, 75, 70, 65, 60, 55, 50, 45, 40, 35, 30 }, // TopMan
            new[] { 240, 230, 220, 210, 200, 190, 180, 170, 160, 150, 140 }, // ShadeMan
            new[] { 120, 115, 110, 105, 100, 95, 90, 85, 80, 75, 70 }, // BurnMan
            new[] { 230, 220, 210, 200, 190, 180, 170, 160, 150, 140, 130 }, // ColdMan
            new[] { 200, 190, 180, 170, 160, 150, 140, 130, 120, 110, 100 }, // SparkMan
            new[] { 220, 210, 200, 190, 180, 170, 160, 150, 140, 130, 120 }, // LaserMan
            new[] { 130, 125, 120, 115, 110, 105, 100, 95, 90, 85, 80 }, // KendoMan
            new[] { 80, 75, 70, 65, 60, 55, 50, 45, 40, 35, 30 }, // VideoMan
            new[] { 80, 75, 70, 65, 60, 55, 50, 45, 40, 35, 30 }, // Bass
            new[] { 80, 75, 70, 65, 60, 55, 50, 45, 40, 35, 30 }, // Bass (second record)
        };

        public static readonly string[] ProgramNames =
        {
            "NONE", "SprArmr", "Custom1", "Custom2", "MegFldr1", "MegFldr2",
            "GigFldr1", "FstBarr", "Shield", "Reflect", "AntiMagc", "FlotShoe",
            "AirShoes", "UnderSht", "SneakRun", "OilBody", "Fish", "Battery",
            "Jungle", "Collect", "Humor", "BustPack", "BodyPack", "HubBatc",
            "BugStop", "SoulClen", "Rush", "Beat", "Tango", "HeatWepn",
            "AquaWepn", "ElecWepn", "WoodWepn", "Invisibl", "Attack+1", "Speed+1",
            "Charge+1", "AttckMAX", "SpeedMAX", "ChargMAX", "WeapLV+1", "HP+50",
            "HP+100", "HP+200", "HP+300", "HP+400", "HP+500",
        };

        /// <summary>For each program, the colour initial of each of its four variant slots, - where the program has no such slot.</summary>
        public static readonly string[] ProgramColors =
        {
            "----", "---R", "---B", "---Y", "-P-G", "---G", "R---", "---W",
            "---B", "---B", "---R", "---G", "B---", "W---", "--Y-", "---R",
            "-B--", "---Y", "G---", "-W--", "-P--", "R---", "B---", "W---",
            "W---", "-W--", "--Y-", "B---", "-G--", "----", "----", "----",
            "----", "----", "WPY-", "WPY-", "WPY-", "WPY-", "WPY-", "WPY-",
            "----", "WPY-", "WPY-", "WPY-", "WPY-", "WPY-", "WPY-",
        };

        public static readonly string[] KeyItemNames =
        {
            "PET", "Earbuds", "RcvPatch", "CyberBat", "???Data", "BootDatA",
            "BootDatB", "SmTrophy", "FireID", "Paper", "Memo", "HintData",
            "Data1", "Data2", "Data3", "Data4", "Data5", "CyberTop",
            "Secret1", "Secret2", "Secret3", "Secret4", "LabData", "GoldbugM",
            "GoldbugF", "Mmbrship", "FreePass", "IceCream", "OxyTank", "ShukoKey",
            "SolSensr", "MdTrophy", "LgTrophy", "NetPassp", "KeyDataA", "KeyDataB",
            "KeyDataC", "KeyDataD", "Mirror", "Comb", "BigTree", "Statue",
            "MghtyBlw", "StrmKiss", "Lecture", "WizCat", "WizRat", "WzDragon",
            "MagcSeal", "WildDnce", "BadJoke", "GoodNose", "Scratch", "GoodEyes",
            "Thrust", "War", "Emotion", "Comedy", "Pride", "Bird",
            "Dance", "Lance", "Zombie", "ToyPart", "Dancer", "Politicn",
            "FarmRobo", "GunDelSl", "CrmScarf", "RdUndies", "WalshP37", "Otenko",
            "Sunlight", "Moonlght", "MissSun", "Skylight", "Taiyohh!", "Mo-o-m!",
            "BaldHead", "C-Slider", "TownKyDt", "DadsNote", "CybSutra", "CybCryst",
            "PlTicket", "RoomKey", "BraveryM", "StrngthM", "WisdomM", "KindnesM",
            "HigsbyAd", "HigsbyKy", "GrasFlut", "VirusCln", "CybrJrky", "Video1",
            "Video2", "Video3", "BmbShoes", "DumpKey", "Transmtr", "License1",
            "License2", "License3", "GateData", "WaterGun", "FireBstr", "Shovel",
            "BoardPrt", "JetPart", "WingPart", "RedKey", "BlueKey", "GreenKey",
            "YelowKey", "WhiteKey", "BlackKey", "CopyKey", "RecvrDrp", "LionKey",
            "CursDoll", "NebulaCd", "ChefKey", "Ingrdnts", "KindData", "JomonCde",
            "CybrSwrd", "WaterGod", "SpinWhit", "SpinPink", "SpinYllw", "SpinRed",
            "SpinBlue", "SpinGrn", "MaylCode", "DexCode", "YaiCode", "HotelCde",
            "YumlandC", "NetFricC", "SharoCde", "CastlCde", "SpaceCde", "MaylBanr",
            "DexBannr", "YaiBannr", "JomonBnr", "CastlBnr", "HotelBnr", "SpaceBnr",
        };
    }
}
