using BehaviorTreeLib.Core;
using BehaviorTreeLib.Composite;
using UnityEngine;
using UnityDemo.Nodes;

namespace UnityDemo
{
    public class GuardAI : MonoBehaviour
    {
        [Header("Enemy Search")]
        [SerializeField] private string _enemyTag = "Enemy";
        [SerializeField] private float _detectionRange = 10f;

        [Header("Patrol")]
        [SerializeField] private Transform _patrolPointA;
        [SerializeField] private Transform _patrolPointB;

        [Header("Combat")]
        [SerializeField] private float _attackRange = 2f;
        [SerializeField] private float _moveSpeed = 3f;
        [SerializeField] private int _damage = 25;
        [SerializeField] private float _attackCooldown = 2f;

        private Transform _enemy;
        private Node _root;

        private void Start()
        {
            if (_patrolPointA == null || _patrolPointB == null)
            {
                Debug.LogError("GuardAI: не назначены точки патрулирования.", this);
                enabled = false;
                return;
            }

            Sequence attackSequence = new Sequence();

            attackSequence.AddChild(
                new CheckEnemyInRange(
                    transform,
                    () => _enemy,
                    _detectionRange
                )
            );

            attackSequence.AddChild(
                new MoveTo(
                    transform,
                    () => _enemy,
                    _moveSpeed,
                    _attackRange
                )
            );

            attackSequence.AddChild(
                new Attack(
                    transform,
                    () => _enemy,
                    _attackRange,
                    _damage,
                    _attackCooldown
                )
            );

            Selector root = new Selector();

            root.AddChild(attackSequence);

            root.AddChild(
                new PatrolAction(
                    transform,
                    _patrolPointA,
                    _patrolPointB,
                    _moveSpeed
                )
            );

            _root = root;
        }

        private void Update()
        {
            FindNearestEnemy();
            _root?.Tick();
        }

        private void FindNearestEnemy()
        {
            GameObject[] enemies;

            try
            {
                enemies = GameObject.FindGameObjectsWithTag(_enemyTag);
            }
            catch (UnityException)
            {
                Debug.LogError($"GuardAI: тег {_enemyTag} не существует.", this);
                enabled = false;
                return;
            }

            Transform nearest = null;
            float nearestDistance = _detectionRange;

            foreach (GameObject enemy in enemies)
            {
                if (enemy == null || !enemy.activeInHierarchy)
                    continue;

                float distance = Vector3.Distance(
                    transform.position,
                    enemy.transform.position
                );

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy.transform;
                }
            }

            _enemy = nearest;
        }
    }
}
