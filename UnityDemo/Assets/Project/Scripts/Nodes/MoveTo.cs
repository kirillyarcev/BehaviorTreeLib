
using System;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using UnityEngine;

namespace UnityDemo.Nodes
{
    public class MoveTo : ActionNode
    {
        private readonly Transform _agent;
        private readonly Func<Transform> _targetProvider;
        private readonly float _speed;
        private readonly float _stoppingDistance;
        private readonly KnightMovement _animation;

        public MoveTo(
            Transform agent,
            Func<Transform> targetProvider,
            float speed,
            float stoppingDistance = 0.2f)
        {
            _agent = agent ?? throw new ArgumentNullException(nameof(agent));
            _targetProvider = targetProvider ??
                throw new ArgumentNullException(nameof(targetProvider));

            if (speed <= 0)
                throw new ArgumentOutOfRangeException(nameof(speed));

            if (stoppingDistance < 0)
                throw new ArgumentOutOfRangeException(nameof(stoppingDistance));

            _speed = speed;
            _stoppingDistance = stoppingDistance;
            _animation = agent.GetComponentInChildren<KnightMovement>();
        }

        public override NodeStatus Tick()
        {
            Transform target = _targetProvider();

            if (target == null || !target.gameObject.activeInHierarchy)
            {
                _animation?.SetMoving(false);
                return NodeStatus.Failure;
            }

            Vector3 direction = target.position - _agent.position;
            direction.y = 0;

            float distance = direction.magnitude;

            if (distance <= _stoppingDistance)
            {
                _animation?.SetMoving(false);
                return NodeStatus.Success;
            }

            _animation?.SetMoving(true);

            if (direction.sqrMagnitude > 0.001f)
            {
                _agent.rotation = Quaternion.Slerp(
                    _agent.rotation,
                    Quaternion.LookRotation(direction),
                    Time.deltaTime * 8f
                );
            }

            Vector3 targetPosition = target.position;
            targetPosition.y = _agent.position.y;

            _agent.position = Vector3.MoveTowards(
                _agent.position,
                targetPosition,
                _speed * Time.deltaTime
            );

            return NodeStatus.Running;
        }
    }
}
