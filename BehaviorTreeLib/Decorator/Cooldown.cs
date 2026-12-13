
using System;
using System.Diagnostics;
using BehaviorTreeLib.Core;

namespace BehaviorTreeLib.Decorator
{
    public class Cooldown : Node
    {
        private readonly Node _child;
        private readonly float _cooldownTime;
        private readonly Stopwatch _stopwatch;

        /// <summary>
        /// Создаёт декоратор Cooldown, ограничивающий частоту выполнения дочернего узла.
        /// </summary>
        /// <param name="child">Дочерний узел.</param>
        /// <param name="cooldownTime">Время задержки в секундах.</param>
        public Cooldown(Node child, float cooldownTime)
        {
            if (child == null)
            {
                throw new ArgumentNullException(nameof(child));
            }
            if (cooldownTime <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cooldownTime));
            }

            _child = child;
            _cooldownTime = cooldownTime;
            _stopwatch = new Stopwatch();
        }

        public override NodeStatus Tick()
        {
            if (_stopwatch.IsRunning && _stopwatch.Elapsed.TotalSeconds < _cooldownTime)
            {
                return NodeStatus.Failure;
            }

            NodeStatus status = _child.Tick();

            if (status == NodeStatus.Running)
            {
                return NodeStatus.Running;
            }

            _stopwatch.Restart();

            return status;
        }
    }
}
