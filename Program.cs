using System;
using PCGEngine.Tier1;

namespace PCGEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--headless")
            {
                string outputDir   = args.Length > 1 ? args[1] : "output";
                int    runsPerGroup = args.Length > 2 ? int.Parse(args[2]) : 1000;
                new HeadlessTester().RunExperiments(outputDir, runsPerGroup);
            }
            else
            {
                GraphTester.RunTest();
                Console.WriteLine("\n[Tip] Run with '--headless [outputDir] [runsPerGroup]' for batch experiments.");
                Console.WriteLine("      e.g.:  dotnet run -- --headless output 1000");
            }
        }
    }
}
