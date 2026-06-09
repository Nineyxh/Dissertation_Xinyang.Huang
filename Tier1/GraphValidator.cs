using System;
using System.Collections.Generic;
using System.Linq;

namespace PCGEngine.Tier1
{
    public class GraphValidator
    {
        private class SearchState
        {
            public MissionNode CurrentNode { get; }
            public ElementType CurrentElement { get; }
            public List<string> PathHistory { get; }

            public SearchState(MissionNode node, ElementType element, List<string> history)
            {
                CurrentNode = node;
                CurrentElement = element;
                PathHistory = new List<string>(history) { node.NodeID };
            }

            public string StateHash => $"{CurrentNode.NodeID}_{CurrentElement}";
        }

        public bool IsGraphSolvable(MissionGraph graph, MissionNode startNode, MissionNode goalNode, out List<string> successfulPath)
        {
            successfulPath = new List<string>();
            if (graph == null || startNode == null || goalNode == null) return false;

            Queue<SearchState> queue = new Queue<SearchState>();
            HashSet<string> visitedStates = new HashSet<string>();

            var initialState = new SearchState(startNode, ElementType.None, new List<string>());
            queue.Enqueue(initialState);
            visitedStates.Add(initialState.StateHash);

            while (queue.Count > 0)
            {
                var currentState = queue.Dequeue();

                if (currentState.CurrentNode == goalNode)
                {
                    successfulPath = currentState.PathHistory;
                    return true;
                }

                var outgoingEdges = graph.Edges.Where(e => e.FromNode == currentState.CurrentNode).ToList();

                foreach (var edge in outgoingEdges)
                {
                    MissionNode nextNode = edge.ToNode;
                    ElementType nextElementState = currentState.CurrentElement;
                    bool canTraverse = true;

                    if (nextNode.Type == NodeType.Catalyst)
                    {
                        nextElementState = ElementRules.GetGeneratedElement(nextNode.AssociatedElement);
                    }
                    else if (nextNode.Type == NodeType.CycleGate)
                    {
                        nextElementState = currentState.CurrentElement;
                    }
                    else if (nextNode.Type == NodeType.Seal)
                    {
                        canTraverse = ElementRules.CanBreakSeal(currentState.CurrentElement, nextNode.AssociatedElement);
                    }

                    if (canTraverse)
                    {
                        var newState = new SearchState(nextNode, nextElementState, currentState.PathHistory);
                        if (!visitedStates.Contains(newState.StateHash))
                        {
                            visitedStates.Add(newState.StateHash);
                            queue.Enqueue(newState);
                        }
                    }
                }
            }

            return false;
        }
    }
}
