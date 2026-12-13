
using System;
using System.Collections.Generic;
using BehaviorTreeLib.Composite;
using BehaviorTreeLib.Core;
using Xunit;

namespace BehaviorTreeLib.Tests
{
    public class SelectorTests
    {
        [Fact]
        public void FirstChildSuccess_ShouldReturnSuccess()
        {
            var first = new TestNode(NodeStatus.Success);
            var second = new TestNode(NodeStatus.Failure);
            var selector = new Selector();

            selector.AddChild(first);
            selector.AddChild(second);

            NodeStatus result = selector.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(0, second.TickCount);
        }

        [Fact]
        public void AllChildrenFailure_ShouldReturnFailure()
        {
            var first = new TestNode(NodeStatus.Failure);
            var second = new TestNode(NodeStatus.Failure);
            var selector = new Selector();

            selector.AddChild(first);
            selector.AddChild(second);

            NodeStatus result = selector.Tick();

            Assert.Equal(NodeStatus.Failure, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(1, second.TickCount);
        }

        [Fact]
        public void SecondChildSuccess_ShouldReturnSuccess()
        {
            var first = new TestNode(NodeStatus.Failure);
            var second = new TestNode(NodeStatus.Success);
            var third = new TestNode(NodeStatus.Failure);
            var selector = new Selector();

            selector.AddChild(first);
            selector.AddChild(second);
            selector.AddChild(third);

            NodeStatus result = selector.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(1, second.TickCount);
            Assert.Equal(0, third.TickCount);
        }

        [Fact]
        public void FirstChildRunning_ShouldReturnRunning()
        {
            var first = new TestNode(NodeStatus.Running);
            var second = new TestNode(NodeStatus.Success);
            var selector = new Selector();

            selector.AddChild(first);
            selector.AddChild(second);

            NodeStatus result = selector.Tick();

            Assert.Equal(NodeStatus.Running, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(0, second.TickCount);
        }

        [Fact]
        public void SecondChildRunning_ShouldReturnRunning()
        {
            var first = new TestNode(NodeStatus.Failure);
            var second = new TestNode(NodeStatus.Running);
            var third = new TestNode(NodeStatus.Success);
            var selector = new Selector();

            selector.AddChild(first);
            selector.AddChild(second);
            selector.AddChild(third);

            NodeStatus result = selector.Tick();

            Assert.Equal(NodeStatus.Running, result);
            Assert.Equal(1, first.TickCount);
            Assert.Equal(1, second.TickCount);
            Assert.Equal(0, third.TickCount);
        }

        [Fact]
        public void EmptySelector_ShouldReturnFailure()
        {
            var selector = new Selector();

            NodeStatus result = selector.Tick();

            Assert.Equal(NodeStatus.Failure, result);
        }

        [Fact]
        public void TickAfterRunning_ShouldStartFromFirstChild()
        {
            var first = new TestNode(
                NodeStatus.Failure,
                NodeStatus.Failure);

            var second = new TestNode(
                NodeStatus.Running,
                NodeStatus.Success);

            var selector = new Selector();

            selector.AddChild(first);
            selector.AddChild(second);

            NodeStatus firstResult = selector.Tick();
            NodeStatus secondResult = selector.Tick();

            Assert.Equal(NodeStatus.Running, firstResult);
            Assert.Equal(NodeStatus.Success, secondResult);
            Assert.Equal(2, first.TickCount);
            Assert.Equal(2, second.TickCount);
        }

        [Fact]
        public void AddChild_NullChild_ShouldThrowExceptionOnTick()
        {
            var selector = new Selector();

            selector.AddChild(null);

            Assert.Throws<NullReferenceException>(() => selector.Tick());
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
