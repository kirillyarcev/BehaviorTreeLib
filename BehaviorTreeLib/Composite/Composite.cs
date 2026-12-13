using System.Collections.Generic;
using BehaviorTreeLib.Core;

namespace BehaviorTreeLib.Composite
{
    public abstract class Composite : Node
    {
        protected List<Node> Children = new List<Node>();

        public Composite AddChild(Node child)
        {
            Children.Add(child);
            return this;
        }
    }
}