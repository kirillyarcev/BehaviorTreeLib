using BehaviorTreeLib.Core;
using BehaviorTreeLib.Composite;
using BehaviorTreeLib.Demo.Nodes;
using BehaviorTreeLib.Demo.World;

namespace BehaviorTreeLib.Demo.AI
{
    public class GuardAI
    {
        private readonly Node _root;

        public GuardAI(GameWorld world)
        {
            Sequence attackSequence = new Sequence();
            attackSequence.AddChild(new EnemyVisibleCondition(world));
            attackSequence.AddChild(new AttackAction(world));
            attackSequence.AddChild(new ReturnToPostAction(world));

            Selector root = new Selector();
            root.AddChild(attackSequence);
            root.AddChild(new PatrolAction(world));

            _root = root;
        }

        public NodeStatus Tick()
        {
            return _root.Tick();
        }
    }
}