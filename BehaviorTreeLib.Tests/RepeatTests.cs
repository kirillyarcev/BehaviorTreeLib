
using System;
using System.Collections.Generic;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Decorator;

namespace BehaviorTreeLib.Tests
{
    public class RepeatTests
    {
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

        [Fact]
        public void Success_ShouldRepeatChildSpecifiedNumberOfTimes()
        {
            var child = new TestNode(
                NodeStatus.Success,
                NodeStatus.Success,
                NodeStatus.Success);

            var repeat = new Repeat(child, 3);

            NodeStatus result = repeat.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(3, child.TickCount);
        }

        [Fact]
        public void Failure_ShouldCountAsCompletedRepeat()
        {
            var child = new TestNode(
                NodeStatus.Failure,
                NodeStatus.Failure);

            var repeat = new Repeat(child, 2);

            NodeStatus result = repeat.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(2, child.TickCount);
        }

        [Fact]
        public void Running_ShouldReturnRunning()
        {
            var child = new TestNode(NodeStatus.Running);

            var repeat = new Repeat(child, 2);

            NodeStatus result = repeat.Tick();

            Assert.Equal(NodeStatus.Running, result);
            Assert.Equal(1, child.TickCount);
        }

        [Fact]
        public void Running_ShouldResumeRepeatingOnNextTick()
        {
            var child = new TestNode(
                NodeStatus.Running,
                NodeStatus.Success,
                NodeStatus.Success);

            var repeat = new Repeat(child, 2);

            NodeStatus firstResult = repeat.Tick();
            NodeStatus secondResult = repeat.Tick();

            Assert.Equal(NodeStatus.Running, firstResult);
            Assert.Equal(NodeStatus.Success, secondResult);
            Assert.Equal(3, child.TickCount);
        }

        [Fact]
        public void MixedStatuses_ShouldCountAllCompletedRepeats()
        {
            var child = new TestNode(
                NodeStatus.Success,
                NodeStatus.Failure,
                NodeStatus.Success);

            var repeat = new Repeat(child, 3);

            NodeStatus result = repeat.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(3, child.TickCount);
        }

        [Fact]
        public void TickAfterCompletion_ShouldStartRepeatingAgain()
        {
            var child = new TestNode(
                NodeStatus.Success,
                NodeStatus.Success,
                NodeStatus.Success,
                NodeStatus.Success);

            var repeat = new Repeat(child, 2);

            repeat.Tick();
            NodeStatus result = repeat.Tick();

            Assert.Equal(NodeStatus.Success, result);
            Assert.Equal(4, child.TickCount);
        }

        [Fact]
        public void Constructor_NullChild_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new Repeat(null!, 2));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidRepeatCount_ShouldThrowException(int count)
        {
            var child = new TestNode(NodeStatus.Success);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Repeat(child, count));
        }
    }
}
