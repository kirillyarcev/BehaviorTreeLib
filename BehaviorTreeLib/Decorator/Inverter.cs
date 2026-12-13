using BehaviorTreeLib.Core;
using System;

namespace BehaviorTreeLib.Decorator
{
    public class Inverter : Node
    {
        private readonly Node _child;
        public Inverter(Node node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            _child = node;
        }

        public override NodeStatus Tick()
        {
            NodeStatus status = _child.Tick();

            if (status == NodeStatus.Success)
            {
                return NodeStatus.Failure;
            }
            if (status == NodeStatus.Failure)
            {
                return NodeStatus.Success;
            }
            return NodeStatus.Running;
        }
    }
}
