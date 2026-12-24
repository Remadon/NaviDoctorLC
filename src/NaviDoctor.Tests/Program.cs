using System;

namespace NaviDoctor.Tests
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Bn4SaveTests.RunAll();
            GbaDetectionTests.RunAll();
            RealSaveTests.RunAll();
            Goalposts.RunAll();

            Check.PrintPending();
            Console.WriteLine();
            Console.WriteLine(Check.Passed + " passed, " + Check.Failed + " failed, " + Check.Pending + " goalposts not reached yet.");
            return Check.Failed == 0 ? 0 : 1;
        }
    }
}
