
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Decorator;

namespace BehaviorTreeLib.Tests
{
    public class CooldownTests
    {
        private class TestNode : Node
        {
            public int TickCount { get; private set; }
            public NodeStatus Status { get; set; } = NodeStatus.Success;

            public override NodeStatus Tick()
            {
                TickCount++;
                return Status;
            }
        }

        [Fact]
        public void FirstTick_ShouldExecuteChild()
        {
            var child = new TestNode();
            var cooldown = new Cooldown(child, 1f);

            NodeStatus result = cooldown.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(1, child.TickCount);
        }
        [Fact]
        public void SecondTickDuringCooldown_ShouldReturnFailure()
        {
            var child = new TestNode();
            var cooldown = new Cooldown(child, 5f);

            cooldown.Tick();
            NodeStatus result = cooldown.Tick();

            Assert.Equal(NodeStatus.Failure, result);
            Assert.Equal(1, child.TickCount);
        }
        [Fact]
        public void TickAfterCooldown_ShouldExecuteChildAgain()
        {
            var child = new TestNode();
            var cooldown = new Cooldown(child, 0.1f);

            cooldown.Tick();

            Thread.Sleep(150);

            NodeStatus result = cooldown.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(2, child.TickCount);
        }
        [Fact]
        public void RunningChild_ShouldNotStartCooldown()
        {
            var child = new TestNode
            {
                Status = NodeStatus.Running
            };

            var cooldown = new Cooldown(child, 5f);

            NodeStatus firstResult = cooldown.Tick();
            NodeStatus secondResult = cooldown.Tick();

            Assert.Equal(NodeStatus.Running, firstResult);
            Assert.Equal(NodeStatus.Running, secondResult);
            Assert.Equal(2, child.TickCount);
        }
        [Fact]
        public void Constructor_NullChild_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new Cooldown(null!, 1f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_InvalidCooldownTime_ShouldThrowException(float time)
        {
            var child = new TestNode();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Cooldown(child, time));
        }
    }
}
