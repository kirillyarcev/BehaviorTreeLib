using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using BehaviorTreeLib.Demo.World;

namespace BehaviorTreeLib.Demo.Nodes
{
    public class EnemyVisibleCondition : ConditionNode
    {
        private readonly GameWorld _world;

        public EnemyVisibleCondition(GameWorld world)
        {
            _world = world;
        }

        public override NodeStatus Tick()
        {
            return _world.IsEnemyVisible
                ? NodeStatus.Success
                : NodeStatus.Failure;
        }
    }
}