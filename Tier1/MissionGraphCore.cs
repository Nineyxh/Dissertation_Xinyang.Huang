using System;
using System.Collections.Generic;

namespace PCGEngine.Tier1
{
    public enum ElementType
    {
        None = 0,
        Metal = 1,
        Wood = 2,
        Water = 3,
        Fire = 4,
        Earth = 5
    }

    public enum NodeType
    {
        Start,
        Goal,
        Catalyst,
        Seal,
        Merge,
        CycleGate,
        Wildcard
    }

    public class MissionNode
    {
        public string NodeID { get; private set; }
        public NodeType Type { get; private set; }
        public ElementType AssociatedElement { get; private set; }

        public MissionNode(string id, NodeType type, ElementType element = ElementType.None)
        {
            NodeID = id;
            Type = type;
            AssociatedElement = element;
        }

        public override string ToString()
        {
            return $"[{Type}:{AssociatedElement}]";
        }
    }

    public class MissionEdge
    {
        public MissionNode FromNode { get; private set; }
        public MissionNode ToNode { get; private set; }

        public MissionEdge(MissionNode from, MissionNode to)
        {
            FromNode = from;
            ToNode = to;
        }
    }

    public static class ElementRules
    {
        public static ElementType GetGeneratedElement(ElementType source)
        {
            switch (source)
            {
                case ElementType.Metal: return ElementType.Water;
                case ElementType.Water: return ElementType.Wood;
                case ElementType.Wood: return ElementType.Fire;
                case ElementType.Fire: return ElementType.Earth;
                case ElementType.Earth: return ElementType.Metal;
                default: return ElementType.None;
            }
        }

        public static bool CanBreakSeal(ElementType playerState, ElementType sealElement)
        {
            if (playerState == ElementType.None) return false;

            return (playerState == ElementType.Metal && sealElement == ElementType.Wood) ||
                   (playerState == ElementType.Wood && sealElement == ElementType.Earth) ||
                   (playerState == ElementType.Earth && sealElement == ElementType.Water) ||
                   (playerState == ElementType.Water && sealElement == ElementType.Fire) ||
                   (playerState == ElementType.Fire && sealElement == ElementType.Metal);
        }
    }
}
