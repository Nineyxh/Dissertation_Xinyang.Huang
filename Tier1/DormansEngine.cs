using System;
using System.Collections.Generic;
using System.Linq;

namespace PCGEngine.Tier1
{
    public class DormansRewriter
    {
        private int _nodeCounter = 0;

        public bool ApplyLockKeyRule(MissionGraph graph, MissionNode fromNode, MissionNode toNode,
                                     ElementType element)
        {
            if (!graph.Edges.Any(e => e.FromNode == fromNode && e.ToNode == toNode))
                return false;

            graph.RemoveEdge(fromNode, toNode);

            _nodeCounter++;
            var key   = new MissionNode($"Key_{_nodeCounter}",  NodeType.Catalyst, element);
            var lock_ = new MissionNode($"Lock_{_nodeCounter}", NodeType.Seal,     element);

            graph.AddNode(key);
            graph.AddNode(lock_);
            graph.AddEdge(fromNode, key);
            graph.AddEdge(key,      lock_);
            graph.AddEdge(lock_,    toNode);

            return true;
        }

        public bool ApplyBranchRule(MissionGraph graph, MissionNode fromNode, MissionNode toNode,
                                    ElementType element1, ElementType element2)
        {
            if (!graph.Edges.Any(e => e.FromNode == fromNode && e.ToNode == toNode))
                return false;
            if (element1 == element2)
                return false;

            graph.RemoveEdge(fromNode, toNode);

            _nodeCounter++;
            var merge = new MissionNode($"DorMerge_{_nodeCounter}", NodeType.Merge);
            graph.AddNode(merge);
            graph.AddEdge(merge, toNode);

            var key1  = new MissionNode($"Key_{_nodeCounter}a",  NodeType.Catalyst, element1);
            var lock1 = new MissionNode($"Lock_{_nodeCounter}a", NodeType.Seal,     element1);
            graph.AddNode(key1); graph.AddNode(lock1);
            graph.AddEdge(fromNode, key1);
            graph.AddEdge(key1,     lock1);
            graph.AddEdge(lock1,    merge);

            var key2  = new MissionNode($"Key_{_nodeCounter}b",  NodeType.Catalyst, element2);
            var lock2 = new MissionNode($"Lock_{_nodeCounter}b", NodeType.Seal,     element2);
            graph.AddNode(key2); graph.AddNode(lock2);
            graph.AddEdge(fromNode, key2);
            graph.AddEdge(key2,     lock2);
            graph.AddEdge(lock2,    merge);

            return true;
        }

        public MissionGraph GenerateGraph(MissionGraph graph, int iterations, Random rng,
                                          double branchProbability = 0.0)
        {
            for (int i = 0; i < iterations; i++)
            {
                var edges = graph.Edges.ToList();
                if (edges.Count == 0) break;

                var edge = edges[rng.Next(edges.Count)];

                if (branchProbability > 0.0 && rng.NextDouble() < branchProbability)
                {
                    ElementType e1 = (ElementType)rng.Next(1, 6);
                    ElementType e2 = (ElementType)((int)e1 % 5 + 1);
                    ApplyBranchRule(graph, edge.FromNode, edge.ToNode, e1, e2);
                }
                else
                {
                    ElementType element = (ElementType)rng.Next(1, 6);
                    ApplyLockKeyRule(graph, edge.FromNode, edge.ToNode, element);
                }
            }
            return graph;
        }
    }
}
