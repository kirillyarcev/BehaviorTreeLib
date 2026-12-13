using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using Xunit;

namespace BehaviorTreeLib.Tests
{
    public class ConditionNodeTests
    {
        [Theory]
        [InlineData(NodeStatus.Success)]
        [InlineData(NodeStatus.Failure)]
        [InlineData(NodeStatus.Running)]
        public void Tick_ShouldReturnExpectedStatus(NodeStatus expected)
        {
            var node = new TestConditionNode(expected);

            Assert.Equal(expected, node.Tick());
        }

        [Fact]
        public void ConditionNode_ShouldInheritFromNode()
        {
            var node = new TestConditionNode(NodeStatus.Success);

            Assert.IsAssignableFrom<Node>(node);
        }

        private class TestConditionNode : ConditionNode
        {
            private readonly NodeStatus _status;

            public TestConditionNode(NodeStatus status)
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
