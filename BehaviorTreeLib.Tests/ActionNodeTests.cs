using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using Xunit;

namespace BehaviorTreeLib.Tests
{
    public class ActionNodeTests
    {
        [Theory]
        [InlineData(NodeStatus.Success)]
        [InlineData(NodeStatus.Failure)]
        [InlineData(NodeStatus.Running)]
        public void Tick_ShouldReturnExpectedStatus(NodeStatus expected)
        {
            var node = new TestActionNode(expected);

            Assert.Equal(expected, node.Tick());
        }

        [Fact]
        public void ActionNode_ShouldInheritFromNode()
        {
            var node = new TestActionNode(NodeStatus.Success);

            Assert.IsAssignableFrom<Node>(node);
        }

        private class TestActionNode : ActionNode
        {
            private readonly NodeStatus _status;

            public TestActionNode(NodeStatus status)
            {
                _status = status;
            }

            public override NodeStatus Tick()
            {
                return _status;
            }
        }
    }
}
