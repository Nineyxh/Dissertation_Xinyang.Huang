using System;
using System.Collections.Generic;
using System.Linq;

namespace PCGEngine.Tier1
{
    public class MissionGraph
    {
        public List<MissionNode> Nodes { get; private set; } = new List<MissionNode>();
        public List<MissionEdge> Edges { get; private set; } = new List<MissionEdge>();

        public void AddNode(MissionNode node) => Nodes.Add(node);

        public void AddEdge(MissionNode from, MissionNode to) =>
            Edges.Add(new MissionEdge(from, to));

        public void RemoveEdge(MissionNode from, MissionNode to) =>
            Edges.RemoveAll(e => e.FromNode == from && e.ToNode == to);
    }

    public class GrammarRewriter
    {
        private int _nodeCounter = 0;

   
        private ElementType GetElementThatOvercomes(ElementType sealElement)
        {
            return sealElement switch
            {
                ElementType.Wood  => ElementType.Metal,
                ElementType.Earth => ElementType.Wood,
                ElementType.Water => ElementType.Earth,
                ElementType.Fire  => ElementType.Water,
                ElementType.Metal => ElementType.Fire,
                _                 => ElementType.None,
            };
        }

        private ElementType GetCatalystElementForRequiredState(ElementType requiredPlayerState)
        {
            return requiredPlayerState switch
            {
                ElementType.Water => ElementType.Metal,  
                ElementType.Wood  => ElementType.Water,  
                ElementType.Fire  => ElementType.Wood,   
                ElementType.Earth => ElementType.Fire,   
                ElementType.Metal => ElementType.Earth,  
                _                 => ElementType.None,
            };
        }

        private ElementType GetCatalystElementForSeal(ElementType sealElement) =>
            GetCatalystElementForRequiredState(GetElementThatOvercomes(sealElement));


        public bool ApplyLockKeyRule(MissionGraph graph, MissionNode fromNode, MissionNode toNode,
                                     ElementType randomSealElement)
        {
            if (!graph.Edges.Any(e => e.FromNode == fromNode && e.ToNode == toNode))
                return false;

            graph.RemoveEdge(fromNode, toNode);

            _nodeCounter++;
            var catalyst = new MissionNode($"Catalyst_{_nodeCounter}", NodeType.Catalyst,
                               GetCatalystElementForSeal(randomSealElement));
            var seal     = new MissionNode($"Seal_{_nodeCounter}",     NodeType.Seal, randomSealElement);

            graph.AddNode(catalyst); graph.AddNode(seal);
            graph.AddEdge(fromNode, catalyst);
            graph.AddEdge(catalyst, seal);
            graph.AddEdge(seal,     toNode);

            return true;
        }


        public bool ApplyBranchRule(MissionGraph graph, MissionNode fromNode, MissionNode toNode,
                                    ElementType branch1Seal, ElementType branch2Seal)
        {
            if (!graph.Edges.Any(e => e.FromNode == fromNode && e.ToNode == toNode))
                return false;
            if (branch1Seal == branch2Seal)
                return false;

            graph.RemoveEdge(fromNode, toNode);

            _nodeCounter++;
            var merge = new MissionNode($"Merge_{_nodeCounter}", NodeType.Merge);
            graph.AddNode(merge);
            graph.AddEdge(merge, toNode);

            // branch 1
            var cat1  = new MissionNode($"Catalyst_{_nodeCounter}a", NodeType.Catalyst,
                            GetCatalystElementForSeal(branch1Seal));
            var seal1 = new MissionNode($"Seal_{_nodeCounter}a", NodeType.Seal, branch1Seal);
            graph.AddNode(cat1); graph.AddNode(seal1);
            graph.AddEdge(fromNode, cat1);
            graph.AddEdge(cat1,     seal1);
            graph.AddEdge(seal1,    merge);

            // branch 2
            var cat2  = new MissionNode($"Catalyst_{_nodeCounter}b", NodeType.Catalyst,
                            GetCatalystElementForSeal(branch2Seal));
            var seal2 = new MissionNode($"Seal_{_nodeCounter}b", NodeType.Seal, branch2Seal);
            graph.AddNode(cat2); graph.AddNode(seal2);
            graph.AddEdge(fromNode, cat2);
            graph.AddEdge(cat2,     seal2);
            graph.AddEdge(seal2,    merge);

            return true;
        }


        public bool ApplyCycleEdge(MissionGraph graph, MissionNode fromNode, MissionNode toNode,
                                    ElementType triggerElement)
        {
            if (fromNode == toNode) return false;
            if (graph.Nodes.Any(n => n.NodeID.StartsWith("CycleGate") &&
                graph.Edges.Any(e => e.FromNode == fromNode && e.ToNode == n) &&
                graph.Edges.Any(e => e.FromNode == n && e.ToNode == toNode))) return false;

            _nodeCounter++;
            var cycleGate = new MissionNode($"CycleGate_{_nodeCounter}", NodeType.CycleGate, triggerElement);
            graph.AddNode(cycleGate);
            graph.AddEdge(fromNode,  cycleGate);
            graph.AddEdge(cycleGate, toNode);
            return true;
        }
    }
}
