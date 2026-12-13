using BehaviorTreeLib.Core;
using System;
using System.Collections.Generic;

namespace BehaviorTreeLib.Composite
{
    public abstract class Composite : Node
    {
        protected List<Node> Children = new List<Node>();

        public Composite AddChild(Node child)
        {
            if (child == null)
            {
                throw new ArgumentNullException(nameof(child));
            }

            Children.Add(child);
            return this;
        }
    }
}