
using System;
using BehaviorTreeLib.Composite;
using BehaviorTreeLib.Core;
using Xunit;

namespace BehaviorTreeLib.Tests
{
    public class SequenceTests
    {
        [Fact]
        public void AllChildrenSuccess_ShouldReturnSuccess()
        {
            var first = new TestNode(NodeStatus.Success);
            var second = new TestNode(NodeStatus.Success);
            var sequence = new Sequence();

            sequence.AddChild(first);
            sequence.AddChild(second);

            NodeStatus result = sequence.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(1, second.TickCount);
        }

        [Fact]
        public void FirstChildFailure_ShouldReturnFailure()
        {
            var first = new TestNode(NodeStatus.Failure);
            var second = new TestNode(NodeStatus.Success);
            var sequence = new Sequence();

            sequence.AddChild(first);
            sequence.AddChild(second);

            NodeStatus result = sequence.Tick();

            Assert.Equal(NodeStatus.Failure, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(0, second.TickCount);
        }

        [Fact]
        public void SecondChildFailure_ShouldReturnFailure()
        {
            var first = new TestNode(NodeStatus.Success);
            var second = new TestNode(NodeStatus.Failure);
            var third = new TestNode(NodeStatus.Success);
            var sequence = new Sequence();

            sequence.AddChild(first);
            sequence.AddChild(second);
            sequence.AddChild(third);

            NodeStatus result = sequence.Tick();

            Assert.Equal(NodeStatus.Failure, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(1, second.TickCount);
            Assert.Equal(0, third.TickCount);
        }

        [Fact]
        public void FirstChildRunning_ShouldReturnRunning()
        {
            var first = new TestNode(NodeStatus.Running);
            var second = new TestNode(NodeStatus.Success);
            var sequence = new Sequence();

            sequence.AddChild(first);
            sequence.AddChild(second);

            NodeStatus result = sequence.Tick();

            Assert.Equal(NodeStatus.Running, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(0, second.TickCount);
        }

        [Fact]
        public void SecondChildRunning_ShouldReturnRunning()
        {
            var first = new TestNode(NodeStatus.Success);
            var second = new TestNode(NodeStatus.Running);
            var third = new TestNode(NodeStatus.Success);
            var sequence = new Sequence();

            sequence.AddChild(first);
            sequence.AddChild(second);
            sequence.AddChild(third);

            NodeStatus result = sequence.Tick();

            Assert.Equal(NodeStatus.Running, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(1, second.TickCount);
            Assert.Equal(0, third.TickCount);
        }

        [Fact]
        public void EmptySequence_ShouldReturnSuccess()
        {
            var sequence = new Sequence();

            NodeStatus result = sequence.Tick();

            Assert.Equal(NodeStatus.Success, result);
        }

        [Fact]
        public void TickAfterRunning_ShouldStartFromFirstChild()
        {
            var first = new TestNode(
                NodeStatus.Success,
                NodeStatus.Success);

            var second = new TestNode(
                NodeStatus.Running,
                NodeStatus.Success);

            var sequence = new Sequence();

            sequence.AddChild(first);
            sequence.AddChild(second);

            NodeStatus firstResult = sequence.Tick();
            NodeStatus secondResult = sequence.Tick();

            Assert.Equal(NodeStatus.Running, firstResult);
            Assert.Equal(NodeStatus.Success, secondResult);
            Assert.Equal(2, first.TickCount);
            Assert.Equal(2, second.TickCount);
        }

        [Fact]
        public void AddChild_NullChild_ShouldThrowExceptionOnTick()
        {
            var sequence = new Sequence();

            sequence.AddChild(null);

            Assert.Throws<NullReferenceException>(() => sequence.Tick());
        }

        private class TestNode : Node
        {
            private readonly Queue<NodeStatus> _statuses;

            public int TickCount { get; private set; }

            public TestNode(params NodeStatus[] statuses)
            {
                _statuses = new Queue<NodeStatus>(statuses);
            }

            public override NodeStatus Tick()
            {
                TickCount++;
                return _statuses.Dequeue();
            }
        }
    }
}
