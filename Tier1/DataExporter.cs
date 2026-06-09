using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PCGEngine.Tier1
{
    public struct TestResult
    {
        public int    Seed;
        public string Group;
        public string RuleSet;
        public double BranchProbability;
        public int    Iterations;
        public bool   Solvable;
        public int    NodeCount;
        public int    EdgeCount;
        public double BranchingFactor;
        public int    CycleCount;
        public int    CriticalPathLength;
        public double SpatialUtilization;
        public bool   PhysicallySolvable;
        public int    PhysicalPathLength;
    }

    public static class DataExporter
    {
        private const string CsvHeader =
            "Seed,Group,RuleSet,BranchProbability,Iterations,Solvable,NodeCount,EdgeCount," +
            "BranchingFactor,CycleCount,CriticalPathLength,SpatialUtilization," +
            "PhysicallySolvable,PhysicalPathLength";

        public static void ExportCsv(IEnumerable<TestResult> results, string filePath)
        {
            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);
            writer.WriteLine(CsvHeader);

            foreach (var r in results)
            {
                writer.WriteLine(
                    $"{r.Seed},{r.Group},{r.RuleSet},{r.BranchProbability:F2},{r.Iterations}," +
                    $"{(r.Solvable ? 1 : 0)},{r.NodeCount},{r.EdgeCount}," +
                    $"{r.BranchingFactor:F4},{r.CycleCount}," +
                    $"{r.CriticalPathLength},{r.SpatialUtilization:F4}," +
                    $"{(r.PhysicallySolvable ? 1 : 0)},{r.PhysicalPathLength}");
            }

            Console.WriteLine($"[DataExporter] CSV saved → {Path.GetFullPath(filePath)}");
        }
    }
}
