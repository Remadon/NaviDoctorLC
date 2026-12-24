using System;

namespace NaviDoctor.Tests
{
    /// <summary>
    /// Builds a made-up but valid BN4 save from scratch. The encryption and checksum are written out again here on purpose,
    /// separately from Bn4Save, so a mistake in one would show up as a disagreement with the other.
    /// </summary>
    public static class Bn4Fixture
    {
        public const int Size = 0x8000;
        public const int PlainTail = 0x73D2;

        public static byte[] Build(int shift = 0xF8, byte key = 0x5A, uint zenny = 1000, uint bugFrags = 12, bool padded = false)
        {
            var p = new byte[Size];
            int t = 0x2208 + shift;

            p[0x1550] = (byte)shift; p[0x1551] = (byte)(shift >> 8);
            p[0x1554] = key;
            string title = "ROCKMANEXE4 20031022";
            for (int i = 0; i < title.Length; i++) p[t + i] = (byte)title[i];

            // the source tables the game's check bytes are made from: any bytes will do, so use a repeatable sequence
            uint seed = 12345;
            Func<byte> next = () => { seed = seed * 1103515245 + 12345; return (byte)(seed >> 16); };
            foreach (int at in new[] { 0x240, 0x3D0, 0x670, 0x19A0 })
            {
                int len = at == 0x240 ? 0x190 : at == 0x3D0 ? 0x100 : 0x200;
                for (int i = 0; i < len; i++) p[at + i] = next();
            }
            // nothing owned yet: every check byte is 255 - source
            for (int i = 0; i < 0x190; i++) p[0x5768 + shift + i] = (byte)(255 - p[0x240 + i]);
            for (int i = 0; i < 0x200; i++) p[0x58FC + shift + i] = (byte)(255 - p[0x670 + i]);
            for (int i = 0; i < 0x200; i++) p[0x5B00 + shift + i] = (byte)(255 - p[0x19A0 + i]);

            p[0x73D0] = 0x34; p[0x73D1] = 0x12; // the pack counter
            for (int i = 0; i < 22; i++)        // no clear times
            {
                p[0x1610 + 2 * i] = 0xFF; p[0x1611 + 2 * i] = 0xFF;
                p[0x7230 + 2 * i] = 0xFF; p[0x7231 + 2 * i] = 0xFF;
            }

            Put32(p, 0x180, 0xA5A5C3C3);
            Put32(p, 0x1E94, 0x0F1E2D3C);
            Put32(p, t - 0x64, zenny);
            Put32(p, t - 0x60, bugFrags);
            Put32(p, 0x5D04 + shift, zenny ^ 0xA5A5C3C3);
            Put32(p, 0x5D0C + shift, bugFrags ^ 0x0F1E2D3C);

            // checksum: every byte below 0x73D2 except the checksum itself, plus 0x22
            uint sum = 0x22;
            for (int i = 0; i < PlainTail; i++) sum += p[i];
            Put32(p, t - 0x20, sum);

            var raw = new byte[Size];
            for (int i = 0; i < Size; i++)
            {
                bool encrypted = i < PlainTail && !(i >= 0x1554 && i <= 0x1557);
                raw[i] = encrypted ? (byte)(p[i] ^ key) : p[i];
            }
            // bytes after 0x73D2 are not encrypted: put recognisable ones there so a change would be seen
            for (int i = PlainTail; i < Size; i++) raw[i] = (byte)(i * 7 + 3);
            if (!padded) return raw;
            // the 128 KiB file an emulator writes: the same 32 KiB, then erased-flash padding
            var big = new byte[0x20000];
            for (int i = 0; i < big.Length; i++) big[i] = i < Size ? raw[i] : (byte)0xFF;
            return big;
        }

        public static void Put32(byte[] b, int at, uint v)
        {
            b[at] = (byte)v; b[at + 1] = (byte)(v >> 8); b[at + 2] = (byte)(v >> 16); b[at + 3] = (byte)(v >> 24);
        }

        /// <summary>The decrypted view of a file, for tests that look at specific bytes.</summary>
        public static byte[] Plain(byte[] raw)
        {
            byte key = raw[0x1554];
            var p = (byte[])raw.Clone();
            for (int i = 0; i < PlainTail; i++)
                if (!(i >= 0x1554 && i <= 0x1557)) p[i] = (byte)(raw[i] ^ key);
            return p;
        }

        /// <summary>A save for game 1: nothing but the version string in the clear at 0x3FC.</summary>
        public static byte[] BuildBn1()
        {
            var raw = new byte[Size];
            string s = "ROCKMAN EXE 20010727";
            for (int i = 0; i < s.Length; i++) raw[0x3FC + i] = (byte)s[i];
            return raw;
        }
    }
}
