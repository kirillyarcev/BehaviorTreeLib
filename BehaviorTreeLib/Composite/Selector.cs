using BehaviorTreeLib.Core;

namespace BehaviorTreeLib.Composite
{
    public class Selector : Composite
    {
        public override NodeStatus Tick()
        {
            foreach (Node child in Children)
            {
                NodeStatus status = child.Tick();

                if (status == NodeStatus.Success)
                {
                    return NodeStatus.Success;
                }
                if (status == NodeStatus.Running)
                {
                    return NodeStatus.Running;
                }
            }
            return NodeStatus.Failure;
        }
    }
}
