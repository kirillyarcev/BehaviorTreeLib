using System;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using UnityEngine;

namespace UnityDemo.Nodes
{
    public class PatrolAction : ActionNode
    {
        private readonly Transform _guard;
        private readonly Transform[] _points;
        private readonly float _speed;
        private readonly KnightMovement _animation;

        private int _currentPoint;

        public PatrolAction(Transform guard, Transform pointA, Transform pointB, float speed)
        {
            _guard = guard ?? throw new ArgumentNullException(nameof(guard));

            if (pointA == null)
                throw new ArgumentNullException(nameof(pointA));

            if (pointB == null)
                throw new ArgumentNullException(nameof(pointB));

            if (speed <= 0)
                throw new ArgumentOutOfRangeException(nameof(speed));

            _points = new[] { pointA, pointB };
            _speed = speed; 
            _animation = guard.GetComponentInChildren<KnightMovement>();
        }

        public override NodeStatus Tick()
        {
            Transform target = _points[_currentPoint];

            Vector3 direction = target.position - _guard.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.001f)
            {
                _guard.rotation = Quaternion.Slerp(
                    _guard.rotation,
                    Quaternion.LookRotation(direction),
                    Time.deltaTime * 8f
                );
            }

            float distance = Vector3.Distance(_guard.position, target.position);

            if (distance < 0.1f)
            {
                _currentPoint = (_currentPoint + 1) % _points.Length;
                _animation?.SetMoving(false);
                return NodeStatus.Running;
            }

            _animation?.SetMoving(true);

            _guard.position = Vector3.MoveTowards(
                _guard.position,
                target.position,
                _speed * Time.deltaTime
            );

            return NodeStatus.Running;
        }
    }
}