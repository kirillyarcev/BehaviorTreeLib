
using System;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Decorator;

namespace BehaviorTreeLib.Tests
{
    public class InverterTests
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
        public void Success_ShouldReturnFailure()
        {
            var child = new TestNode { Status = NodeStatus.Success };
            var inverter = new Inverter(child);

            NodeStatus result = inverter.Tick();

            Assert.Equal(NodeStatus.Failure, result);
            Assert.Equal(1, child.TickCount);
        }

        [Fact]
        public void Failure_ShouldReturnSuccess()
        {
            var child = new TestNode { Status = NodeStatus.Failure };
            var inverter = new Inverter(child);

            NodeStatus result = inverter.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(1, child.TickCount);
        }

        [Fact]
        public void Running_ShouldReturnRunning()
        {
            var child = new TestNode { Status = NodeStatus.Running };
            var inverter = new Inverter(child);

            NodeStatus result = inverter.Tick();

            Assert.Equal(NodeStatus.Running, result);
            Assert.Equal(1, child.TickCount);
        }

        [Fact]
        public void Constructor_NullChild_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new Inverter(null!));
        }

        [Fact]
        public void Tick_ShouldExecuteChildEveryTime()
        {
            var child = new TestNode { Status = NodeStatus.Success };
            var inverter = new Inverter(child);

            inverter.Tick();
            inverter.Tick();
            inverter.Tick();

            Assert.Equal(3, child.TickCount);
        }
    }
}
