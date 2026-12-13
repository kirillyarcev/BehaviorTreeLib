using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using BehaviorTreeLib.Demo.World;
using System;

namespace BehaviorTreeLib.Demo.Nodes
{
    public class ReturnToPostAction : ActionNode
    {
        private readonly GameWorld _world;

        public ReturnToPostAction(GameWorld world)
        {
            _world = world;
        }

        public override NodeStatus Tick()
        {
            if (_world.IsAtPost)
            {
                return NodeStatus.Success;
            }

            Console.WriteLine("Стражник возвращается на пост.");
            _world.IsAtPost = true;

            return NodeStatus.Success;
        }
    }
}