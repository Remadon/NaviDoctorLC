using System;
using System.Collections.Generic;

namespace NaviDoctor.Tests
{
    /// <summary>A tiny test runner. There is no test framework on purpose: the build has no package restore step.</summary>
    public static class Check
    {
        public static int Passed, Failed, Pending;
        static readonly List<string> Failures = new List<string>();
        static readonly List<string> PendingList = new List<string>();

        public static void Run(string name, Action test)
        {
            try
            {
                test();
                Passed++;
                Console.WriteLine("  ok       " + name);
            }
            catch (Exception ex)
            {
                Failed++;
                Failures.Add(name + ": " + ex.Message);
                Console.WriteLine("  FAILED   " + name + "\n             " + ex.Message);
            }
        }

        /// <summary>A goalpost: something that has to be true one day, with what is needed to make it testable.</summary>
        public static void Goalpost(string name, string needs)
        {
            Pending++;
            PendingList.Add(name + "  -  needs " + needs);
        }

        public static void Section(string title)
        {
            Console.WriteLine();
            Console.WriteLine(title);
        }

        public static void PrintPending()
        {
            if (PendingList.Count == 0) return;
            Console.WriteLine();
            Console.WriteLine("Goalposts not reached yet (" + PendingList.Count + "):");
            foreach (string p in PendingList) Console.WriteLine("  pending  " + p);
        }

        public static void True(bool condition, string what)
        {
            if (!condition) throw new Exception("expected: " + what);
        }

        public static void Equal<T>(T expected, T actual, string what)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception(what + ": expected " + expected + " but got " + actual);
        }

        public static void Throws<TEx>(Action a, string what) where TEx : Exception
        {
            try { a(); }
            catch (TEx) { return; }
            throw new Exception(what + ": expected " + typeof(TEx).Name);
        }

        /// <summary>Asserts that exactly these offsets differ between two byte arrays: no more, no fewer.</summary>
        public static void ChangedExactly(byte[] before, byte[] after, ICollection<int> expected, string what)
        {
            Equal(before.Length, after.Length, what + " (length)");
            var changed = new SortedSet<int>();
            for (int i = 0; i < before.Length; i++) if (before[i] != after[i]) changed.Add(i);
            var missing = new SortedSet<int>(expected);
            missing.ExceptWith(changed);
            var extra = new SortedSet<int>(changed);
            extra.ExceptWith(expected);
            if (extra.Count > 0 || missing.Count > 0)
                throw new Exception(what + ": unexpected changes at [" + Hex(extra) + "]; expected changes that did not happen at [" + Hex(missing) + "]");
        }

        static string Hex(IEnumerable<int> offsets)
        {
            var parts = new List<string>();
            foreach (int o in offsets) parts.Add("0x" + o.ToString("X"));
            return string.Join(", ", parts);
        }
    }
}
