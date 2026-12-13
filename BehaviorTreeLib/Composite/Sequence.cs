using BehaviorTreeLib.Core;

namespace BehaviorTreeLib.Composite
{
    public class Sequence : Composite
    {
        public override NodeStatus Tick()
        {
            foreach (Node child in Children)
            {
                NodeStatus status = child.Tick();

                if (status == NodeStatus.Failure)
                {
                    return NodeStatus.Failure;
                }
                if (status == NodeStatus.Running)
                {
                    return NodeStatus.Running;
                }
            }
            return NodeStatus.Success;
        }
    }
}