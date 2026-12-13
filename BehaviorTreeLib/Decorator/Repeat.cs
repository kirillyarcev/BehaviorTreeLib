using BehaviorTreeLib.Core;
using System;

namespace BehaviorTreeLib.Decorator
{
    public class Repeat : Node
    {
        private readonly Node _child;
        private readonly int _repeatCount;
        private int _completedRepeats;
        public Repeat (Node child, int repeatCount)
        {
            if (child == null)
            {
                throw new ArgumentNullException(nameof(child));
            }
            if (repeatCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(repeatCount));
            }
            _child = child;
            _repeatCount = repeatCount;
            _completedRepeats = 0;
        }

        public override NodeStatus Tick()
        {
            while (_completedRepeats < _repeatCount)
            {
                NodeStatus status = _child.Tick();
                if (status == NodeStatus.Success)
                {
                    _completedRepeats ++;
                }
                if (status == NodeStatus.Failure)
                {
                    _completedRepeats++;
                }
                if (status == NodeStatus.Running)
                {
                    return NodeStatus.Running;
                }
            }
            _completedRepeats = 0;
            return NodeStatus.Success;
        }
    }
}
