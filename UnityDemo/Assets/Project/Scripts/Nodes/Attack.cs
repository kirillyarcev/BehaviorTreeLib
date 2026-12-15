using System;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using UnityEngine;

namespace UnityDemo.Nodes
{
    public class Attack : ActionNode
    {
        private readonly Transform _guard;
        private readonly Func<Transform> _enemyProvider;
        private readonly float _range;
        private readonly int _damage;
        private readonly float _attackCooldown;

        private readonly KnightMovement _movement;

        private float _lastAttackTime = -1f;

        public Attack(
            Transform guard,
            Func<Transform> enemyProvider,
            float range,
            int damage,
            float attackCooldown = 2f)
        {
            _guard = guard ?? throw new ArgumentNullException(nameof(guard));
            _enemyProvider = enemyProvider ?? throw new ArgumentNullException(nameof(enemyProvider));

            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range));

            if (damage <= 0)
                throw new ArgumentOutOfRangeException(nameof(damage));

            if (attackCooldown <= 0)
                throw new ArgumentOutOfRangeException(nameof(attackCooldown));

            _range = range;
            _damage = damage;
            _attackCooldown = attackCooldown;

            _movement = guard.GetComponentInChildren<KnightMovement>();
        }

        public override NodeStatus Tick()
        {
            Transform enemy = _enemyProvider();

            if (enemy == null || !enemy.gameObject.activeInHierarchy)
                return NodeStatus.Failure;

            float distance = Vector3.Distance(_guard.position, enemy.position);

            if (distance > _range)
                return NodeStatus.Failure;

            EnemyHealth health = enemy.GetComponent<EnemyHealth>();

            if (health == null)
                return NodeStatus.Failure;

            if (_lastAttackTime >= 0 &&
                Time.time - _lastAttackTime < _attackCooldown)
            {
                return NodeStatus.Running;
            }

            _lastAttackTime = Time.time;

            Debug.Log("Стражник атакует!");

            _movement?.PlayAttack();
            health.TakeDamage(_damage);

            return NodeStatus.Running;
        }
    }
}