using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using BehaviorTreeLib.Demo.World;
using System;

namespace BehaviorTreeLib.Demo.Nodes
{
    public class PatrolAction : ActionNode
    {
        private readonly GameWorld _world;

        public PatrolAction(GameWorld world)
        {
            _world = world;
        }

        public override NodeStatus Tick()
        {
            if (_world.IsEnemyVisible)
            {
                return NodeStatus.Failure;
            }

            Console.WriteLine("Стражник патрулирует территорию.");
            return NodeStatus.Success;
        }
    }
}