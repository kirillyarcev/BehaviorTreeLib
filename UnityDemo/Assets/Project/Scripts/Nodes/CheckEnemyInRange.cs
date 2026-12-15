
using System;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using UnityEngine;

namespace UnityDemo.Nodes
{
    public class CheckEnemyInRange : ConditionNode
    {
        private readonly Transform _guard;
        private readonly Func<Transform> _enemyProvider;
        private readonly float _range;

        public CheckEnemyInRange(
            Transform guard,
            Func<Transform> enemyProvider,
            float range)
        {
            _guard = guard ?? throw new ArgumentNullException(nameof(guard));
            _enemyProvider = enemyProvider ??
                throw new ArgumentNullException(nameof(enemyProvider));

            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range));

            _range = range;
        }

        public override NodeStatus Tick()
        {
            Transform enemy = _enemyProvider();

            if (enemy == null || !enemy.gameObject.activeInHierarchy)
                return NodeStatus.Failure;

            float distance = Vector3.Distance(
                _guard.position,
                enemy.position
            );

            return distance <= _range
                ? NodeStatus.Success
                : NodeStatus.Failure;
        }
    }
}
