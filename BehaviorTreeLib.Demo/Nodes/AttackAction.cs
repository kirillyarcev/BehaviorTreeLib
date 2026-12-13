using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using BehaviorTreeLib.Demo.World;
using System;

namespace BehaviorTreeLib.Demo.Nodes
{
    public class AttackAction : ActionNode
    {
        private readonly GameWorld _world;

        public AttackAction(GameWorld world)
        {
            _world = world;
        }

        public override NodeStatus Tick()
        {
            if (!_world.IsEnemyVisible)
            {
                return NodeStatus.Failure;
            }

            Console.WriteLine("Стражник атакует врага!");
            _world.EnemyHealth -= 25;

            if (_world.EnemyHealth <= 0)
            {
                Console.WriteLine("Враг повержен!");
                _world.IsEnemyVisible = false;
                return NodeStatus.Success;
            }
            _world.IsAtPost = false;
            return NodeStatus.Running;
        }
    }
}