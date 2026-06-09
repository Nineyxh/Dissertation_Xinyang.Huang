using System;
using System.Collections.Generic;
using System.Linq;

namespace PCGEngine.Tier1
{
    public class DormansValidator
    {
        private class SearchState
        {
            public MissionNode          CurrentNode  { get; }
            public HashSet<ElementType> Inventory    { get; }
            public List<string>         PathHistory  { get; }

            public SearchState(MissionNode node, HashSet<ElementType> inventory, List<string> history)
            {
                CurrentNode = node;
                Inventory   = new HashSet<ElementType>(inventory);
                PathHistory = new List<string>(history) { node.NodeID };
            }

            public string StateHash
            {
                get
                {
                    var sorted = string.Join(",", Inventory.Select(e => (int)e).OrderBy(x => x));
                    return $"{CurrentNode.NodeID}_{sorted}";
                }
            }
        }

        public bool IsGraphSolvable(MissionGraph graph, MissionNode startNode, MissionNode goalNode,
                                    out List<string> successfulPath)
        {
            successfulPath = new List<string>();
            if (graph == null || startNode == null || goalNode == null) return false;

            var queue   = new Queue<SearchState>();
            var visited = new HashSet<string>();

            var initial = new SearchState(startNode, new HashSet<ElementType>(), new List<string>());
            queue.Enqueue(initial);
            visited.Add(initial.StateHash);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.CurrentNode == goalNode)
                {
                    successfulPath = current.PathHistory;
                    return true;
                }

                foreach (var edge in graph.Edges.Where(e => e.FromNode == current.CurrentNode))
                {
                    var nextNode      = edge.ToNode;
                    var nextInventory = new HashSet<ElementType>(current.Inventory);
                    bool canTraverse  = true;

                    if (nextNode.Type == NodeType.Catalyst)
                    {
                        nextInventory.Add(nextNode.AssociatedElement);
                    }
                    else if (nextNode.Type == NodeType.Seal)
                    {
                        if (nextInventory.Contains(nextNode.AssociatedElement))
                            nextInventory.Remove(nextNode.AssociatedElement);
                        else
                            canTraverse = false;
                    }

                    if (canTraverse)
                    {
                        var newState = new SearchState(nextNode, nextInventory, current.PathHistory);
                        if (!visited.Contains(newState.StateHash))
                        {
                            visited.Add(newState.StateHash);
                            queue.Enqueue(newState);
                        }
                    }
                }
            }

            return false;
        }
    }
}
