using System;
using System.Collections.Generic;
using System.Linq;
using PCGEngine.Tier2;

namespace PCGEngine.Tier1
{
    public enum RuleSet
    {
        LinearOnly,
        LinearAndBranch,
        LinearAndBranchWithCycle,
        DormansLinear,
        DormansAndBranch,
    }

    public class HeadlessTester
    {
        private readonly GraphValidator      _validator        = new GraphValidator();
        private readonly DormansValidator    _dormansValidator = new DormansValidator();
        private readonly GraphAnalyser       _analyser         = new GraphAnalyser();
        private readonly SpatialLayoutEngine _layout           = new SpatialLayoutEngine();

        public void RunExperiments(string outputDirectory, int runsPerGroup = 1000)
        {
            var all = new List<TestResult>();

            int[] tier1Iters      = { 5, 10, 15, 20, 25, 30 };
            int[] tier1Seeds      = { 0,     1000,  2000,  3000,  4000,  5000  };
            int[] tier1SeedsLB    = { 10000, 11000, 12000, 13000, 14000, 15000 };
            int[] tier1SeedsDorB  = { 20000, 21000, 22000, 23000, 24000, 25000 };
            int[] tier1SeedsDorL  = { 26000, 27000, 28000, 29000, 30000, 31000 };

            int[] tier3Iters   = { 1, 3, 5, 8, 10, 12, 15, 18, 20, 22, 25, 30 };

            Console.WriteLine($"\n[HeadlessTester] runsPerGroup={runsPerGroup}\n");

            Console.WriteLine("── TIER 1: Rule-Set Comparison ──────────────────────────────────");
            for (int k = 0; k < tier1Iters.Length; k++)
            {
                all.AddRange(RunGroup($"Lin_i{tier1Iters[k]:D2}",
                    RuleSet.LinearOnly, 0.0, tier1Iters[k], runsPerGroup, tier1Seeds[k]));
            }
            for (int k = 0; k < tier1Iters.Length; k++)
            {
                all.AddRange(RunGroup($"LB35_i{tier1Iters[k]:D2}",
                    RuleSet.LinearAndBranch, 0.35, tier1Iters[k], runsPerGroup, tier1SeedsLB[k]));
            }
            for (int k = 0; k < tier1Iters.Length; k++)
            {
                all.AddRange(RunGroup($"DorB35_i{tier1Iters[k]:D2}",
                    RuleSet.DormansAndBranch, 0.35, tier1Iters[k], runsPerGroup, tier1SeedsDorB[k]));
            }
            for (int k = 0; k < tier1Iters.Length; k++)
            {
                all.AddRange(RunGroup($"DorL_i{tier1Iters[k]:D2}",
                    RuleSet.DormansLinear, 0.0, tier1Iters[k], runsPerGroup, tier1SeedsDorL[k]));
            }

            Console.WriteLine("── TIER 2: Branch-Probability Sensitivity (iters=15) ───────────");
            all.AddRange(RunGroup("Sens_P20_i15",
                RuleSet.LinearAndBranch, 0.20, 15, runsPerGroup, 30000));
            all.AddRange(RunGroup("Sens_P50_i15",
                RuleSet.LinearAndBranch, 0.50, 15, runsPerGroup, 32000));
            all.AddRange(RunGroup("DorB_Sens_P20_i15",
                RuleSet.DormansAndBranch, 0.20, 15, runsPerGroup, 50000));
            all.AddRange(RunGroup("DorB_Sens_P35_i15",
                RuleSet.DormansAndBranch, 0.35, 15, runsPerGroup, 51000));
            all.AddRange(RunGroup("DorB_Sens_P50_i15",
                RuleSet.DormansAndBranch, 0.50, 15, runsPerGroup, 52000));

            Console.WriteLine("── TIER 3: Iteration-Count Impact (35%) ─────────────────────────");
            for (int k = 0; k < tier3Iters.Length; k++)
            {
                all.AddRange(RunGroup($"Iter3_i{tier3Iters[k]:D2}",
                    RuleSet.LinearAndBranch, 0.35, tier3Iters[k], runsPerGroup, 40000 + k * 1000));
            }
            for (int k = 0; k < tier3Iters.Length; k++)
            {
                all.AddRange(RunGroup($"DorB3_i{tier3Iters[k]:D2}",
                    RuleSet.DormansAndBranch, 0.35, tier3Iters[k], runsPerGroup, 70000 + k * 1000));
            }

            Console.WriteLine("── TIER 4: Cycle-Edge Impact ─────────────────────────────────────");
            all.AddRange(RunGroup("NoCycle_i15",
                RuleSet.LinearAndBranch,          0.35, 15, runsPerGroup, 60000));
            all.AddRange(RunGroup("WithCycle_i15",
                RuleSet.LinearAndBranchWithCycle, 0.35, 15, runsPerGroup, 61000));
            all.AddRange(RunGroup("NoCycle_i30",
                RuleSet.LinearAndBranch,          0.35, 30, runsPerGroup, 62000));
            all.AddRange(RunGroup("WithCycle_i30",
                RuleSet.LinearAndBranchWithCycle, 0.35, 30, runsPerGroup, 63000));

            Console.WriteLine("── TIER 5: Fine-Grained Iteration Search (LB 35%, iters 18–25) ───");
            int[] tier5Iters = { 18, 19, 20, 21, 22, 23, 24, 25 };
            for (int k = 0; k < tier5Iters.Length; k++)
            {
                all.AddRange(RunGroup($"Fine_i{tier5Iters[k]}",
                    RuleSet.LinearAndBranch, 0.35, tier5Iters[k], runsPerGroup, 80000 + k * 1000));
            }

            Console.WriteLine("── TIER 6: Cycle-Edge Crossover Search ───────────────────────────");
            int[] tier6Iters = { 15, 18, 20, 22, 25, 28, 30 };
            for (int k = 0; k < tier6Iters.Length; k++)
            {
                all.AddRange(RunGroup($"T6NC_i{tier6Iters[k]}",
                    RuleSet.LinearAndBranch,          0.35, tier6Iters[k], runsPerGroup, 90000 + k * 2000));
                all.AddRange(RunGroup($"T6WC_i{tier6Iters[k]}",
                    RuleSet.LinearAndBranchWithCycle, 0.35, tier6Iters[k], runsPerGroup, 91000 + k * 2000));
            }

            string csvPath = System.IO.Path.Combine(outputDirectory, "pcg_results.csv");
            DataExporter.ExportCsv(all, csvPath);
            PrintSummary(all);
        }

        private List<TestResult> RunGroup(string groupLabel, RuleSet ruleSet, double branchProbability,
                                          int iterations, int runs, int seedOffset)
        {
            Console.WriteLine($"  [{groupLabel}] {ruleSet} p={branchProbability:F2} iters={iterations} n={runs} seed+{seedOffset}");
            var results = new List<TestResult>(runs);

            for (int i = 0; i < runs; i++)
                results.Add(RunSingle(seedOffset + i, groupLabel, iterations, ruleSet, branchProbability));

            int solvable = results.Count(r => r.Solvable);
            Console.WriteLine($"    → {solvable}/{runs} solvable ({solvable * 100.0 / runs:F1}%)");
            return results;
        }

        private TestResult RunSingle(int seed, string groupLabel, int iterations,
                                     RuleSet ruleSet, double branchProbability)
        {
            var rng   = new Random(seed);
            var graph = new MissionGraph();

            var start = new MissionNode("Start", NodeType.Start);
            var goal  = new MissionNode("Goal",  NodeType.Goal);
            graph.AddNode(start); graph.AddNode(goal);
            graph.AddEdge(start, goal);

            bool solvable;

            if (ruleSet == RuleSet.DormansLinear || ruleSet == RuleSet.DormansAndBranch)
            {
                new DormansRewriter().GenerateGraph(graph, iterations, rng, branchProbability);
                solvable = _dormansValidator.IsGraphSolvable(graph, start, goal, out _);
            }
            else
            {
                var rewriter = new GrammarRewriter();
                int applied  = 0;

                while (applied < iterations)
                {
                    var edges = graph.Edges.ToList();
                    if (edges.Count == 0) break;

                    var edge = edges[rng.Next(edges.Count)];
                    bool success;

                    bool isBranching = ruleSet == RuleSet.LinearAndBranch ||
                                       ruleSet == RuleSet.LinearAndBranchWithCycle;
                    if (isBranching && rng.NextDouble() < branchProbability)
                    {
                        ElementType s1 = (ElementType)rng.Next(1, 6);
                        ElementType s2 = (ElementType)((int)s1 % 5 + 1);
                        success = rewriter.ApplyBranchRule(graph, edge.FromNode, edge.ToNode, s1, s2);
                    }
                    else
                    {
                        ElementType seal = (ElementType)rng.Next(1, 6);
                        success = rewriter.ApplyLockKeyRule(graph, edge.FromNode, edge.ToNode, seal);
                    }

                    if (success) applied++;
                }

                if (ruleSet == RuleSet.LinearAndBranchWithCycle && rng.NextDouble() < 0.2)
                {
                    var candidates = graph.Nodes
                        .Where(n => n.Type != NodeType.Start && n.Type != NodeType.Goal)
                        .ToList();
                    if (candidates.Count >= 2)
                    {
                        var fromNode = candidates[rng.Next(candidates.Count)];
                        var toNode   = candidates[rng.Next(candidates.Count)];
                        rewriter.ApplyCycleEdge(graph, fromNode, toNode, (ElementType)rng.Next(1, 6));
                    }
                }

                solvable = _validator.IsGraphSolvable(graph, start, goal, out _);
            }

            VoxelGrid      grid = _layout.GenerateLayout(graph, start, verbose: false);
            AnalysisResult ar   = _analyser.Analyse(graph, start, goal, grid);

            var occupied   = grid.GetAllOccupiedVoxels();
            Vector3Int startPos = default, goalPos = default;
            bool foundStart = false, foundGoal = false;
            foreach (var kv in occupied)
            {
                if (kv.Value == start) { startPos = kv.Key; foundStart = true; }
                if (kv.Value == goal)  { goalPos  = kv.Key; foundGoal  = true; }
                if (foundStart && foundGoal) break;
            }

            bool physSolvable = false;
            int  physPathLen  = -1;
            if (foundStart && foundGoal)
                (physSolvable, physPathLen) = SpatialValidator.Validate(grid, startPos, goalPos);

            return new TestResult
            {
                Seed               = seed,
                Group              = groupLabel,
                RuleSet            = ruleSet.ToString(),
                BranchProbability  = branchProbability,
                Iterations         = iterations,
                Solvable           = solvable,
                NodeCount          = ar.NodeCount,
                EdgeCount          = ar.EdgeCount,
                BranchingFactor    = ar.BranchingFactor,
                CycleCount         = ar.CycleCount,
                CriticalPathLength = ar.CriticalPathLength,
                SpatialUtilization = ar.SpatialUtilization,
                PhysicallySolvable = physSolvable,
                PhysicalPathLength = physPathLen,
            };
        }

        private void PrintSummary(List<TestResult> all)
        {
            Console.WriteLine("\n========== Experiment Summary ==========");
            Console.WriteLine($"{"Group",-20} {"RuleSet",-26} {"P":>4} {"Iters":>5} {"n":>5} {"Solvable%":>10} {"Nodes":>7} {"Branch":>7} {"CritPath":>9} {"SpatUtil":>9}");
            Console.WriteLine(new string('-', 107));

            var groups = all.GroupBy(r => r.Group)
                            .OrderBy(g => g.First().RuleSet)
                            .ThenBy(g => g.First().BranchProbability)
                            .ThenBy(g => g.First().Iterations);

            foreach (var g in groups)
            {
                var rows = g.ToList();
                var first = rows[0];
                double solv = rows.Count(r => r.Solvable) * 100.0 / rows.Count;
                Console.WriteLine(
                    $"{first.Group,-20} {first.RuleSet,-26} {first.BranchProbability,4:F2}" +
                    $" {first.Iterations,5} {rows.Count,5} {solv,9:F1}%" +
                    $" {rows.Average(r => r.NodeCount),7:F1}" +
                    $" {rows.Average(r => r.BranchingFactor),7:F3}" +
                    $" {rows.Average(r => r.CriticalPathLength),9:F1}" +
                    $" {rows.Average(r => r.SpatialUtilization),9:F3}");
            }

            Console.WriteLine("========================================");
        }
    }
}
